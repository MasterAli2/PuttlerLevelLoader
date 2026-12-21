using Harmony;
using Il2Cpp;
using MelonLoader;
using MelonLoader.TinyJSON;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.PlayerLoop;
using UnityEngine.SceneManagement;


// NOT TODO: disable barrier toggle when editor is active to allow placing OOB
/*

anyways first we add a side bar thing that collapses to the side/outof view on the right
then we add a tool thing like how in unity you can choose beetween move rotate scale etc
were just gonna copy unity as much as possible
also select multiple object with left drag
right drag for camera move
unselected scroll for camera zoom

*/
public class EditorManager : MonoBehaviour
{
    public static EditorManager Instance {get; private set;}

    public bool inEditor = false;
    public bool isActive = false;

    public static bool isActiveStatic
    {
        get
        {
            if (EditorManager.Instance && EditorManager.Instance.isActive)
            {
                return true;
            }

            return false;
        }
    }
    public static bool inEditorStatic
    {
        get
        {
            if (EditorManager.Instance)
            {
                return true;
            }

            return false;
        }
    }

    public float selectCoolDown = 0f;


    // Called main to allow selecting multiple objects in the future
    public BaseSelectableObject? mainSelectedObject;


    // Top Bar State

    public bool snapToGrid = true;

    public bool refFrameGlobal = true;

    public static LevelManager levelManager;

    public EditorManager(IntPtr ptr) : base(ptr) {}

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        levelManager = GetComponent<LevelManager>();

        gameObject.AddComponent<EditorUI>();
        gameObject.AddComponent<EditorToolController>();
        gameObject.AddComponent<EditorCamera>();
        gameObject.AddComponent<EditorPlacer>();
        gameObject.AddComponent<EditorOutline>();

        var a = GameObject.Instantiate(BundleManager.testPrefab);

        LevelBuilder.objectObjectiveBall.AddComponent<ObjectiveBallSelectableObject>();
    }
    
    void Update()
    {
        selectCoolDown = Mathf.Max(selectCoolDown - Time.deltaTime, -1f);

        bool down = Input.GetMouseButtonDown(0);
        if (down && EditorManager.Instance.isActive && selectCoolDown <= 0f && !EditorPlacer.Instance.isPlacing)
        {
            Select();
        }
    }

    void Select()
    {

        if (EventSystem.current.IsPointerOverGameObject())
            return;

        Vector3 mousePos = Utils.pointerWorldPos();
        mousePos.z = Mathf.Abs(Camera.current.transform.position.z);

        Collider2D[] hits = Physics2D.OverlapPointAll(mousePos);
        var tool = EditorToolController.Instance;
        if (tool != null && hits.Any(tool.isEditorToolCollider))
            return;
        
        bool flag = false;
        foreach (Collider2D collider in hits)
        {
            var obj = collider.GetComponentInParent<BaseSelectableObject>();
            if (obj == null) 
            {
                continue;
            }
            if (mainSelectedObject == obj)
            {
                flag = true;
                continue;
            }

            UnSelect();    
            
            SelectObj(obj);

            //obj.OnEditorUpdate();
            
            return;
        }
        if (!flag)
            UnSelect();   
    }

    public void SelectObj(BaseSelectableObject levelObject)
    {
        if (GameManager.Instance.IsStarted)
            return;

        levelObject.OnEditorSelectMain();

        mainSelectedObject = levelObject;
        EditorOutline.addOutline(mainSelectedObject.gameObject);

        EditorToolController.Instance.OnSelect();
    }

    public void UnSelect()
    {
        if (mainSelectedObject == null)
            return;
        EditorOutline.clearOutline();
        mainSelectedObject.OnEditorUnSelectMain();
        mainSelectedObject = null;

        EditorToolController.Instance.OnDeSelect();
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public static void SaveEditorAsIs()
    {
        if (GameManager.Instance.IsStarted)
            return;

        CustomLevel customLevel = LevelManager.currentLevel;

        Vector2 ballPos = LevelBuilder.objectObjectiveBall.transform.position;
        customLevel.ballX = ballPos.x;
        customLevel.ballY = ballPos.y;

        customLevel.levelObjects = new();

        foreach (var obj in LevelManager.currentLevelObjs)
        {

            try
            {
                customLevel.levelObjects.Add(obj.SerializeObject()); 
            }
            catch (Exception e)
            {
                MelonLogger.Error($"Error while saving {obj.GetType()}: {e}");
            }
        }

        LocalData.saveLocalLevel(LevelManager.levelId, customLevel);
    }
}