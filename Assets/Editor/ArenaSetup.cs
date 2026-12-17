using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using ArcaneTowers;
using System.Collections.Generic;

// Put this file in Assets/Editor. Run Arcane Towers > Build Prototype.
public static class ArenaSetup
{
    const string Root = "Assets/PrototypeGenerated";
    static Sprite square, circle;
    static Color blue = new Color(.25f,.65f,.95f), red = new Color(.95f,.32f,.25f);
    [MenuItem("Arcane Towers/Build Prototype")]
    public static void Build()
    {
        if (EditorApplication.isPlaying) return;
        if (GameObject.Find("Prototype Arena") != null) { EditorUtility.DisplayDialog("Arena", "Prototype already exists in this scene.", "OK"); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (TMP_Settings.defaultFontAsset == null) { EditorUtility.DisplayDialog("TextMeshPro", "Import TMP Essential Resources first (Window > TextMeshPro).", "OK"); return; }
        if (!AssetDatabase.IsValidFolder(Root)) AssetDatabase.CreateFolder("Assets", "PrototypeGenerated");
        square = MakeSprite("Square", Color.white, false, "");
        circle = MakeSprite("Circle", Color.white, true, "");
        var root = new GameObject("Prototype Arena").transform;
        var camera = Camera.main;
        if (!camera) { camera = new GameObject("Main Camera").AddComponent<Camera>(); camera.tag = "MainCamera"; }
        camera.transform.position = new Vector3(0,0,-10); camera.orthographic = true; camera.orthographicSize = 12.5f; camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.07f,.09f,.10f);
        var arena = Child("Arena Layout",root).AddComponent<ArenaLayout>();
        Visual("Ground",root,square,new Vector3(0,0),new Vector2(12,20),new Color(.23f,.29f,.24f),-20000);
        Visual("Player Half",root,square,new Vector3(0,-5),new Vector2(12,10),new Color(.20f,.29f,.31f),-19999);
        Visual("Enemy Half",root,square,new Vector3(0,5),new Vector2(12,10),new Color(.32f,.23f,.22f),-19999);
        Visual("Center Line",root,square,Vector3.zero,new Vector2(12,.07f),Color.gray,-19997);
        foreach(float x in new[]{-3f,3f}) Visual("Road",root,square,new Vector3(x,0),new Vector2(2.4f,19),new Color(.42f,.43f,.40f),-19998);
        SetArray(arena,"leftRoad",Road(arena.transform,-3)); SetArray(arena,"rightRoad",Road(arena.transform,3));
        var bulletObj = new GameObject("Bullet"); Visual("Sprite",bulletObj.transform,square,Vector3.zero,new Vector2(.25f,.10f),Color.yellow,15000); bulletObj.AddComponent<Projectile>();
        var projectile = SavePrefab(bulletObj).GetComponent<Projectile>();
        foreach(Team team in new[]{Team.Player,Team.AI})
        {
            string prefix=team==Team.Player?"player":"ai"; float side=team==Team.Player?-1:1;
            Set(arena,prefix+"Fortress",MakeTower(root,team,Lane.Left,true,new Vector3(0,side*8.5f),projectile));
            Set(arena,prefix+"LeftTower",MakeTower(root,team,Lane.Left,false,new Vector3(-3,side*5.5f),projectile));
            Set(arena,prefix+"RightTower",MakeTower(root,team,Lane.Right,false,new Vector3(3,side*5.5f),projectile));
        }
        var cards=new List<CardData>();
        string[] names={"Soldier","Shooter","Mutant","Drone"}; int[] costs={3,3,5,4};
        Color[] colors={new Color(.85f,.85f,.55f),new Color(.45f,.85f,.55f),new Color(.66f,.45f,.83f),new Color(.55f,.8f,.9f)};
        for(int i=0;i<4;i++)
        {
            Sprite icon=MakeSprite(names[i],colors[i],i==3,(i+1).ToString());
            var go=new GameObject(names[i]); var unit=go.AddComponent<Unit>();
            Visual("Body",go.transform,icon,Vector3.zero,Vector2.one*(i==2?1.15f:.75f),Color.white,0);
            MakeBar(go.transform,.65f,.9f,false);
            var data=ScriptableObject.CreateInstance<UnitData>(); data.displayName=names[i]; data.prefab=SavePrefab(go).GetComponent<Unit>();
            data.maxHP=new[]{600f,280f,2200f,250f}[i]; data.damage=new[]{80f,55f,120f,45f}[i]; data.attackCooldown=new[]{1f,.9f,1.5f,.8f}[i]; data.attackRange=new[]{.7f,4.5f,.9f,1.5f}[i]; data.moveSpeed=new[]{1.6f,1.5f,.9f,2.4f}[i]; data.detectionRadius=Mathf.Max(3.5f,data.attackRange); data.bodyRadius=i==2?.55f:.35f;
            data.canTarget=i==2?TargetMask.Building: i==1?TargetMask.Ground|TargetMask.Air|TargetMask.Building:TargetMask.Ground|TargetMask.Building; data.layer=i==3?UnitLayer.Air:UnitLayer.Ground; if(i==1||i==3)data.projectilePrefab=projectile;
            data=SaveAsset(data,names[i]+"Data"); var card=ScriptableObject.CreateInstance<CardData>(); card.displayName=names[i]; card.icon=icon; card.cost=costs[i]; card.unit=data; cards.Add(SaveAsset(card,names[i]+"Card"));
        }
        for(int i=0;i<2;i++)
        {
            string name=i==0?"Fireball":"Heal"; Color c=i==0?new Color(1,.35f,.1f):new Color(.2f,.9f,.4f); var card=ScriptableObject.CreateInstance<CardData>(); card.displayName=name; card.icon=MakeSprite(name,c,true,i==0?"F":"H"); card.type=CardType.Spell; card.cost=i==0?4:3; card.spellKind=i==0?SpellKind.Damage:SpellKind.Heal; card.radius=i==0?2:2.5f; card.amount=i==0?300:80;
            var go=new GameObject(name+"Effect"); go.AddComponent<SpellEffect>(); c.a=.26f; Visual("Area",go.transform,circle,Vector3.zero,Vector2.one*card.radius*2,c,12000); card.spellPrefab=SavePrefab(go).GetComponent<SpellEffect>(); cards.Add(SaveAsset(card,name+"Card"));
        }
        var gm=Child("Game Manager",root).AddComponent<GameManager>(); Set(gm,"arena",arena);
        var player=MakeSide(root,Team.Player,cards); var enemy=MakeSide(root,Team.AI,cards);
        var ai=enemy.gameObject.AddComponent<AIController>(); Set(ai,"cards",enemy);
        var input=player.gameObject.AddComponent<PlayerInputController>(); Set(input,"playerCards",player); Set(input,"cam",camera);
        if(Object.FindFirstObjectByType<EventSystem>()==null) {var e=Child("EventSystem",root); e.AddComponent<EventSystem>(); e.AddComponent<StandaloneInputModule>();}
        MakeUI(root,player,input);
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        var scenes=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes); if(!scenes.Exists(s=>s.path==scene.path))scenes.Add(new EditorBuildSettingsScene(scene.path,true)); else {for(int i=0;i<scenes.Count;i++)if(scenes[i].path==scene.path)scenes[i]=new EditorBuildSettingsScene(scene.path,true);} EditorBuildSettings.scenes=scenes.ToArray();
        AssetDatabase.SaveAssets(); Selection.activeGameObject=root.gameObject; Debug.Log("Prototype created. Press Play, select 1-4 and click your half.");
    }
    static GameObject Child(string name,Transform p){var g=new GameObject(name);g.transform.SetParent(p,false);return g;}
    static SpriteRenderer Visual(string n,Transform p,Sprite s,Vector3 pos,Vector2 size,Color c,int order){var g=Child(n,p);g.transform.localPosition=pos;g.transform.localScale=new Vector3(size.x,size.y,1);var r=g.AddComponent<SpriteRenderer>();r.sprite=s;r.color=c;r.sortingOrder=order;return r;}
    static Transform[] Road(Transform p,float x){var r=Child(x<0?"LeftRoad":"RightRoad",p).transform;var a=new Transform[4];for(int i=0;i<4;i++){a[i]=Child("WP"+i,r).transform;a[i].localPosition=new Vector3(x,-4.5f+i*3,0);}return a;}
    static Tower MakeTower(Transform p,Team team,Lane lane,bool fortress,Vector3 pos,Projectile projectile){var go=Child(team+" "+(fortress?"Fortress":lane+" Tower"),p);go.transform.localPosition=pos;var t=go.AddComponent<Tower>();var s=Visual("Body",go.transform,square,Vector3.zero,Vector2.one*(fortress?2.1f:1.5f),team==Team.Player?blue:red,-Mathf.RoundToInt(pos.y*100));Set(t,"team",(int)team);Set(t,"lane",(int)lane);Set(t,"isFortress",fortress);Set(t,"maxHP",fortress?3000f:1500f);Set(t,"attackRange",fortress?7f:6f);Set(t,"damage",fortress?90f:60f);Set(t,"attackCooldown",fortress?1f:.9f);Set(t,"sprite",s);Set(t,"destroyedSprite",MakeSprite("Ruins",new Color(.25f,.25f,.25f),false,"X"));Set(t,"projectilePrefab",projectile);MakeBar(go.transform,fortress?1.3f:.95f,fortress?2:1.5f,false);return t;}
    static void MakeBar(Transform p,float y,float width,bool hide){var h=Child("HealthBar",p);h.transform.localPosition=new Vector3(0,y,0);var b=h.AddComponent<HealthBar>();var root=Child("BarRoot",h.transform);Visual("Background",root.transform,square,Vector3.zero,new Vector2(width,.12f),Color.black,20001);var fill=Child("FillPivot",root.transform);fill.transform.localPosition=new Vector3(-width/2,0,0);var renderer=Visual("Fill",fill.transform,square,new Vector3(width/2,0),new Vector2(width,.09f),Color.green,20002);Set(b,"root",root);Set(b,"fill",fill.transform);Set(b,"fillRenderer",renderer);Set(b,"hideWhenFull",hide);}
    static CardSystem MakeSide(Transform p,Team team,List<CardData> list){var g=Child(team+" Systems",p);var e=g.AddComponent<EnergySystem>();var d=g.AddComponent<DeckManager>();SetArray(d,"deck",list.ToArray());Set(d,"shuffleOnStart",false);var c=g.AddComponent<CardSystem>();Set(c,"team",(int)team);Set(c,"deck",d);Set(c,"energy",e);return c;}
    static GameObject SavePrefab(GameObject g){var asset=PrefabUtility.SaveAsPrefabAsset(g,Root+"/"+g.name+".prefab");Object.DestroyImmediate(g);return asset;}
    static T SaveAsset<T>(T a,string name) where T:ScriptableObject {string path=Root+"/"+name+".asset";var old=AssetDatabase.LoadAssetAtPath<T>(path);if(old){EditorUtility.CopySerialized(a,old);Object.DestroyImmediate(a);return old;}AssetDatabase.CreateAsset(a,path);return a;}
    static void Set(Object o,string name,object val){var so=new SerializedObject(o);var p=so.FindProperty(name);if(p==null)throw new System.Exception(o.name+": missing "+name);if(val is Object ob)p.objectReferenceValue=ob;else if(val is bool b)p.boolValue=b;else if(val is int i){if(p.propertyType==SerializedPropertyType.Enum)p.enumValueIndex=i;else p.intValue=i;}else if(val is float f)p.floatValue=f;so.ApplyModifiedPropertiesWithoutUndo();}
    static void SetArray(Object o,string name,Object[] values){var so=new SerializedObject(o);var p=so.FindProperty(name);p.arraySize=values.Length;for(int i=0;i<values.Length;i++)p.GetArrayElementAtIndex(i).objectReferenceValue=values[i];so.ApplyModifiedPropertiesWithoutUndo();}
    static Sprite MakeSprite(string name,Color color,bool round,string mark){string path=Root+"/"+name+".png";var old=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(old)return old;var t=new Texture2D(64,64,TextureFormat.RGBA32,false);for(int y=0;y<64;y++)for(int x=0;x<64;x++){bool inside=!round||(new Vector2(x-31.5f,y-31.5f).sqrMagnitude<31*31);Color c=inside?color:Color.clear;if(inside&&mark!=""&&((x>27&&x<36)||(y>27&&y<36)))c=Color.Lerp(color,Color.black,.5f);t.SetPixel(x,y,c);}t.Apply();System.IO.File.WriteAllBytes(path,t.EncodeToPNG());Object.DestroyImmediate(t);AssetDatabase.ImportAsset(path);var imp=(TextureImporter)AssetImporter.GetAtPath(path);imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;imp.spritePixelsPerUnit=64;imp.filterMode=FilterMode.Point;imp.mipmapEnabled=false;imp.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Sprite>(path);}
    static RectTransform Rect(string name,Transform p,Vector2 min,Vector2 max){var g=new GameObject(name,typeof(RectTransform));g.transform.SetParent(p,false);var r=(RectTransform)g.transform;r.anchorMin=min;r.anchorMax=max;r.offsetMin=r.offsetMax=Vector2.zero;return r;}
    static Image ImageAt(string n,Transform p,Vector2 min,Vector2 max,Color c){var r=Rect(n,p,min,max);var i=r.gameObject.AddComponent<Image>();i.color=c;i.raycastTarget=false;return i;}
    static TMP_Text TextAt(string n,Transform p,Vector2 min,Vector2 max,string text,float size){var r=Rect(n,p,min,max);var t=r.gameObject.AddComponent<TextMeshProUGUI>();t.text=text;t.fontSize=size;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;return t;}
    static Button ButtonAt(string n,Transform p,Vector2 min,Vector2 max){var i=ImageAt(n,p,min,max,new Color(.18f,.21f,.26f));i.raycastTarget=true;var b=i.gameObject.AddComponent<Button>();b.targetGraphic=i;return b;}
    static void MakeUI(Transform root,CardSystem player,PlayerInputController input){
        var g=new GameObject("HUD",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));g.transform.SetParent(root,false);var canvas=g.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;var scaler=g.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1600,900);scaler.matchWidthOrHeight=1;var ui=g.AddComponent<UIManager>();var p=g.transform;
        Set(ui,"playerCards",player);Set(ui,"input",input);Set(ui,"timerText",TextAt("Timer",p,new Vector2(.42f,.94f),new Vector2(.58f,1),"4:00",32));Set(ui,"countdownText",TextAt("Countdown",p,new Vector2(.4f,.42f),new Vector2(.6f,.58f),"3",70));
        var bottom=ImageAt("Card Bar",p,new Vector2(.25f,0),new Vector2(.75f,.095f),new Color(.10f,.12f,.15f,.98f));bottom.raycastTarget=true;var bp=bottom.transform;
        Set(ui,"energyText",TextAt("Energy",bp,new Vector2(0,.28f),new Vector2(.13f,1),"5",28));ImageAt("Energy Track",bp,new Vector2(.02f,.12f),new Vector2(.12f,.24f),Color.gray);var fill=ImageAt("Energy Fill",bp,new Vector2(.02f,.12f),new Vector2(.12f,.24f),new Color(.65f,.35f,.95f));fill.sprite=square;fill.type=Image.Type.Filled;fill.fillMethod=Image.FillMethod.Horizontal;Set(ui,"energyFill",fill);
        var so=new SerializedObject(ui);var slots=so.FindProperty("slots");slots.arraySize=4;
        for(int i=0;i<4;i++){float x=.15f+i*.17f;var b=ButtonAt("Card "+(i+1),bp,new Vector2(x,.07f),new Vector2(x+.155f,.93f));var frame=ImageAt("Selected",b.transform,Vector2.zero,Vector2.one,new Color(.95f,.8f,.25f,.7f));var icon=ImageAt("Icon",b.transform,new Vector2(.12f,.1f),new Vector2(.7f,.9f),Color.white);icon.preserveAspect=true;var cost=TextAt("Cost",b.transform,new Vector2(.7f,.3f),new Vector2(.99f,.95f),"3",22);TextAt("Key",b.transform,new Vector2(.7f,0),new Vector2(.99f,.3f),(i+1).ToString(),14);var slot=slots.GetArrayElementAtIndex(i);slot.FindPropertyRelative("button").objectReferenceValue=b;slot.FindPropertyRelative("icon").objectReferenceValue=icon;slot.FindPropertyRelative("costText").objectReferenceValue=cost;slot.FindPropertyRelative("selectedFrame").objectReferenceValue=frame.gameObject;}
        so.ApplyModifiedPropertiesWithoutUndo();var next=ImageAt("Next",bp,new Vector2(.84f,.15f),new Vector2(.98f,.9f),Color.white);next.preserveAspect=true;Set(ui,"nextCardIcon",next);
        var panel=ImageAt("Result",p,new Vector2(.32f,.32f),new Vector2(.68f,.68f),new Color(.1f,.13f,.17f,.98f));panel.raycastTarget=true;Set(ui,"resultPanel",panel.gameObject);Set(ui,"resultTitle",TextAt("Title",panel.transform,new Vector2(0,.65f),Vector2.one,"VICTORY",48));Set(ui,"resultReason",TextAt("Reason",panel.transform,new Vector2(.05f,.35f),new Vector2(.95f,.65f),"",24));var restart=ButtonAt("Restart",panel.transform,new Vector2(.25f,.08f),new Vector2(.75f,.30f));TextAt("Label",restart.transform,Vector2.zero,Vector2.one,"Restart",28);Set(ui,"restartButton",restart);panel.gameObject.SetActive(false);
    }
}
