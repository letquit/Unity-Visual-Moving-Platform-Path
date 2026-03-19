using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 多平台管理器，用于管理和控制多个可移动平台沿着预设路径移动
/// </summary>
public class MultiplePlatformManager : MonoBehaviour
{
    /// <summary>
    /// 需要生成的平台预制体
    /// </summary>
    [SerializeField] protected GameObject platformToSpawn;
    
    /// <summary>
    /// 移动方向枚举
    /// </summary>
    public enum Direction { Clockwise, CounterClockwise}
    
    /// <summary>
    /// 平台移动方向
    /// </summary>
    [SerializeField] protected Direction direction;
    
    /// <summary>
    /// 是否在路径上生成平台（如果为false，则在自定义位置生成）
    /// </summary>
    [SerializeField] protected bool spawnPlatformsAtPath;
    
    /// <summary>
    /// 平台移动速度
    /// </summary>
    [SerializeField] protected float speed;
    
    /// <summary>
    /// 这是平台将要遵循的路径点；如果不勾选spawnPlatformsAtPath，则所有平台将在每个路径点生成
    /// </summary>
    [Tooltip("This is the paths the platforms will follow; if spawnPlatformsAtPath not checked, the platforms will all spawn at each path point")]
    public List<Vector2> numberOfPaths = new List<Vector2>();
    
    /// <summary>
    /// 如果要在路径上设置平台的自定义位置，可以在此设置每个平台的初始位置
    /// </summary>
    [Tooltip("If you want to setup custom locations on the path for the platforms, you set the initial position of each platform here")]
    public List<Vector2> platformSpawns = new List<Vector2>();
    
    /// <summary>
    /// 如果要在路径上设置平台的自定义位置，可以在此设置每个平台在路径上的初始索引；如果平台位于两个路径点之间，对于顺时针方向，它将移向较大的那个路径点
    /// </summary>
    [Tooltip("If you want to setup custom locations on the path for the platforms, you set the initial index on the path of each platform here; if the platform is in between two paths, the greater of the two is where it would move to for clockwise")]
    public List<int> platformSpawnNextIndex = new List<int>();
    
    /// <summary>
    /// 存储所有生成的平台对象
    /// </summary>
    protected List<GameObject> platforms = new List<GameObject>();

    /// <summary>
    /// 初始化平台，根据spawnPlatformsAtPath标志决定是在路径点还是自定义位置生成平台
    /// </summary>
    protected void Start()
    {
        if (spawnPlatformsAtPath)
        {
            // 在每个路径点生成平台
            for (int i = 0; i < numberOfPaths.Count; i++)
            {
                platforms.Add(Instantiate(platformToSpawn, numberOfPaths[i], Quaternion.identity));
                platforms[i].transform.position = new Vector3(platforms[i].transform.position.x, platforms[i].transform.position.y, 0);
                platforms[i].GetComponent<MoveablePlatform>().index = i;
                CheckPosition(platforms[i]);
            }
        }
        else
        {
            // 在自定义位置生成平台
            for (int i = 0; i < platformSpawns.Count; i++)
            {
                platforms.Add(Instantiate(platformToSpawn, platformSpawns[i], Quaternion.identity));
                platforms[i].transform.position = new Vector3(platforms[i].transform.position.x, platforms[i].transform.position.y, 0);
                if (direction == Direction.Clockwise)
                {
                    platforms[i].GetComponent<MoveablePlatform>().index = platformSpawnNextIndex[i];
                }
                else
                {
                    int next = platformSpawnNextIndex[i] - 1;
                    if (next < 0)
                    {
                        next = numberOfPaths.Count - 1;
                    }
                    platforms[i].GetComponent<MoveablePlatform>().index = next;
                }
                CheckPosition(platforms[i]);
            }
        }
        
    }

    /// <summary>
    /// 每帧更新所有平台的位置
    /// </summary>
    protected void LateUpdate()
    {
        foreach (GameObject platform in platforms)
        {
            MovePlatform(platform);
        }
    }

    /// <summary>
    /// 移动指定的平台到下一个路径点
    /// </summary>
    /// <param name="platform">需要移动的平台游戏对象</param>
    protected virtual void MovePlatform(GameObject platform)
    {
        Vector3 position = new Vector3(numberOfPaths[platform.GetComponent<MoveablePlatform>().index].x,
            numberOfPaths[platform.GetComponent<MoveablePlatform>().index].y, 0);
        platform.transform.position =
            Vector2.MoveTowards(platform.transform.position, position, Time.deltaTime * speed);
        if (platform.transform.position == position)
        {
            CheckPosition(platform);
        }
    }

    /// <summary>
    /// 检查并更新平台的下一个目标路径点索引
    /// </summary>
    /// <param name="platform">需要检查位置的平台游戏对象</param>
    protected virtual void CheckPosition(GameObject platform)
    {
        if (direction == Direction.Clockwise)
        {
            platform.GetComponent<MoveablePlatform>().index++;
            if (platform.GetComponent<MoveablePlatform>().index == numberOfPaths.Count)
            {
                platform.GetComponent<MoveablePlatform>().index = 0;
            }
        }
        else
        {
            platform.GetComponent<MoveablePlatform>().index--;
            if (platform.GetComponent<MoveablePlatform>().index == -1)
            {
                platform.GetComponent<MoveablePlatform>().index = numberOfPaths.Count - 1;
            }
        }
    }
}
