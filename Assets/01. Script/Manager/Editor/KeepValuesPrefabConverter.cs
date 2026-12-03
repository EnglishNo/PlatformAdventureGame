using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

/// <summary>
/// 씬(Scene)에 배치된 일반 GameObject들을 지정한 프리팹(Prefab) 인스턴스로 일괄 변환할 때,
/// 기존 인스펙터(Inspector)의 스크립트 수치뿐만 아니라 Rigidbody2D, Collider, Renderer 등 
/// 모든 컴포넌트의 수치를 그대로 보존(Override)해주는 에디터 툴입니다.
/// </summary>
public class KeepValuesPrefabConverter : EditorWindow
{
    // 변환 시 기준이 될 원본 프리팹 에셋 (Project 창의 파일)
    private GameObject targetPrefab;

    /// <summary>
    /// 상단 메뉴바 [Tools] -> [수치 보존 프리팹 변환기]를 통해 에디터 창을 열어주는 메서드
    /// </summary>
    [MenuItem("Tools/수치 보존 프리팹 변환기")]
    public static void ShowWindow()
    {
        // "프리팹 변환기"라는 타이틀을 가진 커스텀 에디터 윈도우 생성 및 호출
        GetWindow<KeepValuesPrefabConverter>("프리팹 변환기");
    }

    /// <summary>
    /// 에디터 윈도우의 UI를 그리는 GUI 이벤트 함수 (매 프레임/입력 시 실행)
    /// </summary>
    private void OnGUI()
    {
        // 1. 헤더 타이틀 표시
        GUILayout.Label("선택한 오브젝트를 프리팹으로 변환 (모든 컴포넌트 수치 보존)", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        // 2. 연결할 프리팹 원본 드래그 앤 드롭 슬롯 필드
        targetPrefab = (GameObject)EditorGUILayout.ObjectField("연결할 프리팹 원본", targetPrefab, typeof(GameObject), false);

        EditorGUILayout.Space();

        // 3. 변환 실행 버튼
        if (GUILayout.Button("선택한 오브젝트 일괄 변환하기", GUILayout.Height(30)))
        {
            // 예외 처리: targetPrefab이 할당되지 않은 경우 경고창 출력
            if (targetPrefab == null)
            {
                EditorUtility.DisplayDialog("오류", "연결할 프리팹 원본을 드래그해 넣어주세요.", "확인");
                return;
            }

            // 핵심 변환 로직 실행
            ConvertSelectedObjects();
        }
    }

    /// <summary>
    /// 현재 하이어라키(Hierarchy)에서 선택된 오브젝트들을 순회하며 수치를 보존한 채 프리팹으로 교체합니다.
    /// </summary>
    private void ConvertSelectedObjects()
    {
        // 현재 선택된 게임 오브젝트 배열 가져오기
        GameObject[] selectedObjects = Selection.gameObjects;

        // 예외 처리: 선택된 오브젝트가 없을 경우
        if (selectedObjects.Length == 0)
        {
            EditorUtility.DisplayDialog("경고", "하이어라키에서 변환할 오브젝트를 선택해주세요.", "확인");
            return;
        }

        int convertedCount = 0; // 변환 성공 카운트

        // 선택한 각 일반 오브젝트 개별 순회
        foreach (GameObject go in selectedObjects)
        {
            // =========================================================================
            // [STEP 1] 원본 프리팹을 씬에 인스턴스화하여 새 프리팹 오브젝트 생성
            // =========================================================================
            GameObject newPrefabObject = (GameObject)PrefabUtility.InstantiatePrefab(targetPrefab, go.scene);

            // 유니티 Undo(Ctrl+Z) 시스템에 생성 기록 등록
            Undo.RegisterCreatedObjectUndo(newPrefabObject, "Convert to Prefab");

            // 기존 일반 오브젝트의 위치, 회전, 스케일, 부모(Parent), 이름 정보 복사
            newPrefabObject.transform.position = go.transform.position;
            newPrefabObject.transform.rotation = go.transform.rotation;
            newPrefabObject.transform.localScale = go.transform.localScale;
            newPrefabObject.transform.SetParent(go.transform.parent);
            newPrefabObject.name = go.name;

            // =========================================================================
            // [STEP 2] 모든 컴포넌트(Rigidbody2D, Collider, MonoBehavior 등) 수치 직렬화 복사
            // =========================================================================
            Component[] sourceComponents = go.GetComponents<Component>();
            Component[] targetComponents = newPrefabObject.GetComponents<Component>();

            List<Component> usedTargetComponents = new List<Component>();

            foreach (Component sourceComp in sourceComponents)
            {
                // Missing 컴포넌트나 Transform(이미 위에서 위치 정보 복사함)은 스킵
                if (sourceComp == null || sourceComp is Transform) continue;

                System.Type compType = sourceComp.GetType();
                Component matchingTargetComp = null;

                // 새 프리팹 오브젝트에서 동일한 타입의 컴포넌트 검색 (중복 컴포넌트 대응)
                foreach (Component targetComp in targetComponents)
                {
                    if (targetComp != null && targetComp.GetType() == compType && !usedTargetComponents.Contains(targetComp))
                    {
                        matchingTargetComp = targetComp;
                        break;
                    }
                }

                // 매칭되는 컴포넌트가 있을 경우 직렬화 데이터 일괄 복사 (EditorUtility.CopySerialized)
                if (matchingTargetComp != null)
                {
                    // 수치 변경 전 Undo 기록
                    Undo.RecordObject(matchingTargetComp, "Restore Component Values");

                    // EditorUtility.CopySerialized는 C# 스크립트뿐만 아니라 Rigidbody2D, Collider, Renderer 등
                    // 유니티의 모든 빌트인 컴포넌트 수치를 완벽하게 복사하여 Override 상태로 만듭니다.
                    EditorUtility.CopySerialized(sourceComp, matchingTargetComp);

                    // 씬 변경 사항 저장 알림
                    EditorUtility.SetDirty(matchingTargetComp);
                    usedTargetComponents.Add(matchingTargetComp);
                }
            }

            // =========================================================================
            // [STEP 3] 기존 일반 오브젝트 파괴 (Undo 가능)
            // =========================================================================
            Undo.DestroyObjectImmediate(go);
            convertedCount++;
        }

        // 변환 성공 로그 출력
        Debug.Log($"총 {convertedCount}개의 오브젝트가 모든 컴포넌트 수치를 유지한 채 프리팹으로 성공적으로 변환되었습니다!");
    }
}