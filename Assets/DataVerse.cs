using UnityEngine;
using System;
using System.Linq;

public class DataVerse : MonoBehaviour {
    Camera view;
    OrderSeries data;
    Renderer[] bars;
    TextMesh readout;
    int selected=-1, target=-1;
    float dwell;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() { new GameObject("DataVerse").AddComponent<DataVerse>(); }

    TextMesh Label(string value,float y,float size) {
        var t=new GameObject("Label").AddComponent<TextMesh>();
        t.transform.SetParent(transform,false);
        t.transform.localPosition=new Vector3(0,y,-.15f);
        t.anchor=TextAnchor.MiddleCenter;
        t.alignment=TextAlignment.Center;
        t.fontSize=64;
        t.characterSize=size;
        t.richText=false;
        t.text=value;
        return t;
    }
    void Start() {
        view=Camera.main;
        if(!view) view=new GameObject("View").AddComponent<Camera>();
        transform.position=view.transform.position+view.transform.forward*3;
        transform.rotation=view.transform.rotation;
        var panel=GameObject.CreatePrimitive(PrimitiveType.Cube);
        panel.transform.SetParent(transform,false);
        panel.transform.localPosition=new Vector3(0,0,.24f);
        panel.transform.localScale=new Vector3(4.4f,2.7f,.06f);
        panel.GetComponent<Collider>().enabled=false;
        panel.GetComponent<Renderer>().material.color=new Color(.025f,.045f,.11f);
        try {
            var file=Resources.Load<TextAsset>("Orders");
            data=new OrderSeries(file ? file.text : "");
        } catch(FormatException e) { Label(e.Message,0,.011f); return; }
        Label("DATAVERSE   /   MONTHLY ORDERS",1.02f,.017f);
        readout=Label("",.76f,.014f);
        Label("Linear forecast: "+data.Forecast.ToString("0")+" next month   |   Look at a bar to select", -1.03f,.011f);
        bars=new Renderer[data.Values.Length];
        float step=3.8f/bars.Length;
        for(int i=0;i<bars.Length;i++) {
            var bar=GameObject.CreatePrimitive(PrimitiveType.Cube);
            bar.transform.SetParent(transform,false);
            float h=Mathf.Max(.015f,1.14f*data.Values[i]/Math.Max(1,data.Values.Max()));
            float x=step*(i-(bars.Length-1)*.5f);
            bar.transform.localPosition=new Vector3(x,-.64f+h/2,0);
            bar.transform.localScale=new Vector3(step*.72f,h,.24f);
            bars[i]=bar.GetComponent<Renderer>();
            var label=Label(data.Labels[i],-.78f,Mathf.Min(.012f,step/data.Labels[i].Length/4));
            label.transform.localPosition+=Vector3.right*x;
        }
        Select(Array.IndexOf(data.Values,data.Values.Max()));
    }
    void Select(int i) {
        selected=i;
        for(int j=0;j<bars.Length;j++)
            bars[j].material.color=j==i?new Color(.14f,1,.71f):new Color(.32f,.48f,1);
        readout.text=data.Labels[i]+"    "+data.Values[i]+" orders    /    Average "+data.Average.ToString("0.#");
    }
    void Update() {
        if(bars==null || !view) return;
        Ray ray=new Ray(view.transform.position,view.transform.forward);
#if ENABLE_LEGACY_INPUT_MANAGER
        if(!view.stereoEnabled) ray=view.ScreenPointToRay(Input.mousePosition);
#elif ENABLE_INPUT_SYSTEM
        if(!view.stereoEnabled && UnityEngine.InputSystem.Mouse.current!=null)
            ray=view.ScreenPointToRay(UnityEngine.InputSystem.Mouse.current.position.ReadValue());
#endif
        RaycastHit hit;
        int next=Physics.Raycast(ray,out hit,10)?Array.FindIndex(bars,b=>b.transform==hit.transform):-1;
        if(next!=target){target=next; dwell=0;}
        dwell+=Time.deltaTime;
        if(next>=0 && next!=selected && dwell>.35f) Select(next);
    }
}
