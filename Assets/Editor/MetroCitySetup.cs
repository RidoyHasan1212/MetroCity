#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class MetroCitySetup
{
    [MenuItem("MetroCity/Create Demo Scene")]
    public static void CreateDemoScene()
    {
        Directory.CreateDirectory("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        RenderSettings.ambientLight = new Color(.48f, .52f, .58f);
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "City Ground"; ground.transform.localScale = new Vector3(24,1,24);
        ground.GetComponent<Renderer>().sharedMaterial = Mat(new Color(.18f,.2f,.22f));

        // Roads as broad dark strips in a simple grid.
        for (int i=-5;i<=5;i++)
        {
            Cube("Road_NS_"+i, new Vector3(i*18f,.03f,0), new Vector3(7,.08f,220), new Color(.09f,.1f,.12f));
            Cube("Road_EW_"+i, new Vector3(0,.04f,i*18f), new Vector3(220,.08f,7), new Color(.09f,.1f,.12f));
            for (int j=-5;j<=5;j++)
            {
                if (Mathf.Abs(i)%2==0 && Mathf.Abs(j)%2==0)
                {
                    float height = Random.Range(9f,34f);
                    Cube("Building", new Vector3(i*18f+9,height/2,j*18f+9),
                        new Vector3(Random.Range(7f,12f),height,Random.Range(7f,12f)),
                        new Color(Random.Range(.25f,.48f),Random.Range(.28f,.5f),Random.Range(.32f,.56f)));
                }
            }
        }

        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player"; player.tag = "Player"; player.transform.position = new Vector3(0,1.2f,-8);
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        player.AddComponent<CharacterController>();
        player.AddComponent<MetroCityPlayer>();

        var cam = Camera.main;
        if (cam)
        {
            var follow = cam.gameObject.AddComponent<MetroCityCamera>();
            follow.target = player.transform;
        }
        var manager = new GameObject("Game Settings");
        manager.AddComponent<MetroCityQuality>();

        var checkpoint = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        checkpoint.name = "Mission Checkpoint"; checkpoint.transform.position = new Vector3(0,.5f,30);
        checkpoint.transform.localScale = new Vector3(3,.5f,3);
        checkpoint.GetComponent<Collider>().isTrigger = true;
        checkpoint.AddComponent<MetroCityMission>();

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MetroCity_Demo.unity");
        AssetDatabase.Refresh();
        Debug.Log("Metro City demo scene created at Assets/Scenes/MetroCity_Demo.unity");
    }

    static void Cube(string name, Vector3 pos, Vector3 scale, Color color)
    {
        var o=GameObject.CreatePrimitive(PrimitiveType.Cube);
        o.name=name; o.transform.position=pos; o.transform.localScale=scale;
        o.GetComponent<Renderer>().sharedMaterial=Mat(color);
    }
    static Material Mat(Color c)
    {
        var m=new Material(Shader.Find("Standard")); m.color=c; return m;
    }
}
#endif
