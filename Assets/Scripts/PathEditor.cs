#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 自定义编辑器类，用于在Unity编辑器中可视化编辑MultiplePlatformManager组件的路径和平台spawn点
/// </summary>
[CustomEditor(typeof(MultiplePlatformManager), true)]
public class PathEditor : Editor
{
    /// <summary>
    /// 在场景视图中绘制自定义GUI控件，提供可拖拽的路径点和平台spawn点编辑功能
    /// </summary>
    /// <remarks>
    /// 此方法负责：
    /// 1. 绘制绿色路径点（用于路径导航）
    /// 2. 绘制红色平台spawn点（用于平台生成位置）
    /// 3. 提供圆形和矩形手柄进行位置调整
    /// 4. 显示连接线和标签标识
    /// 5. 处理撤销操作和脏标记设置
    /// </remarks>
    protected virtual void OnSceneGUI()
    {
        MultiplePlatformManager manager = target as MultiplePlatformManager;
        if (manager == null) return;

        EditorGUI.BeginChangeCheck();

        // 绘制路径点：使用绿色圆形手柄控制路径导航点
        if (manager.numberOfPaths != null) 
        {
            Handles.color = Color.green;
            for (int i = 0; i < manager.numberOfPaths.Count; i++)
            {
                Vector3 pos = manager.numberOfPaths[i]; 
                Vector3 newPos = Handles.FreeMoveHandle(
                    pos, 
                    0.5f, 
                    Vector3.one * 0.5f, 
                    Handles.CircleHandleCap
                );

                int next = (i + 1) % manager.numberOfPaths.Count;
                Handles.DrawDottedLine(pos, manager.numberOfPaths[next], 5);
                Handles.Label(pos, "Path" + i.ToString());

                manager.numberOfPaths[i] = newPos;
            }
        }

        // 绘制平台spawn点：使用红色矩形手柄控制平台生成位置
        if (manager.platformSpawns != null)
        {
            Handles.color = Color.red;
            for (int i = 0; i < manager.platformSpawns.Count; i++)
            {
                Vector3 pos = manager.platformSpawns[i];
                Vector3 newPos = Handles.FreeMoveHandle(
                    pos, 
                    0.5f, 
                    Vector3.one * 0.5f, 
                    Handles.RectangleHandleCap
                );

                int next = (i + 1) % manager.platformSpawns.Count;
                Handles.DrawDottedLine(pos, manager.platformSpawns[next], 5);
                Handles.Label(pos, "Platform" + i.ToString());

                manager.platformSpawns[i] = newPos;
            }
        }

        // 检测到变化时记录撤销操作并标记对象为已修改
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(manager, "Edit Platform Paths");
            EditorUtility.SetDirty(manager);
        }
    }
}
#endif
