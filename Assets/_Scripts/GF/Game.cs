using GF.EVENT_BUS;
using GF.FrameMANAGER;
using GF.FrameMANAGER.ASSETSMANANGER;
using GF.FrameMANAGER.GAME_MANAGER;
using GF.FrameMANAGER.UIMANANGER;
using GF.GQZL.DATA;
using System.Collections.Generic;
using UnityEngine;
using XLua;



public static class Loger
{
    public static GF.INTERFACE_FRAME.ILOG.ILoger logger = new  GF.FUNCTION.Debugger();  
}

internal class Game : MonoBehaviour
{
    private void Awake()
    {
        App app = new App();
        App.AssetsManager.Do<GameConfig>( new ChangeAssetInfo(TypeOfAsset.Instance , "GameConfig" ,"textasset_temp" ,null) , test , false );
    }

    private void Start()
    {
        Debug.Log(Application.persistentDataPath);
        ToolClassInit();

        ListInitialLengthTest();



    }

    public void ToolClassInit()
    {
        new GameObject("CoroutineMgr").gameObject.AddComponent<GF.CoroutineMgr>();
        new GameObject("MusicPlayer").gameObject.AddComponent<AudioSource>();
    }

    private void test(GameConfig config)
    {
        Debug.Log(config.AbNames[0]);
    }


    //发明的单调排序
    private void Test(int[] s)
    {
        for (int i = 0; i < s.Length; i++)
        {
            for (int j = 0; j < s.Length; j++)
            {
                if (s[i] > s[j] && i < j)
                {
                    int bigger = s[i];
                    int other = s[j];

                    s[i] = other;
                    s[j] = bigger;

                }
            }
        }
        string result = string.Join(", ", s);
        Debug.Log(result);
    }

    #region 测试函数一组

    private void ListInitialLengthTest()
    {
        List<int> ints = new List<int>();
        Debug.Log(ints.Count);
        ints.Add(0);
        ints.Add(1);
        ints.Add(2);
        Debug.Log(ints.Count);
    }
    void GetGameConfig(GameConfig config)
    {
        Debug.Log(config.AbNames[0]);
    }
    #endregion
    }

public class App
{
    string[] ss = new string[] { "textasset_temp"  , "musicasset_temp" , "characterasset_temp"};

    //架构层
    public static AssetMgr AssetsManager  {  get; private set; }//几乎完成
    public static GameMgr GameManager {  get; private set; }//几乎完成
    public static GF.FrameMANAGER.UIMANANGER.UIMgr UIManager{ get; private set; }//未开工
    public static EventBus eventBus { get; private set; }//完成

    //业务层
    public App()
    {
        AppInit();
    }
    private void AppInit()//模块初始化
    {
        AssetsManager = new AssetMgr( new AbControl(ss));
        GameManager = new GameMgr();
        UIManager = new GF.FrameMANAGER.UIMANANGER.UIMgr();
        eventBus = new EventBus();
        
    }
}
