using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class SurvivalHUD : MonoBehaviour
{
    SurvivalGameManager game; FishingLoot fishing; GameObject inventoryPanel; Text inventoryText,prompt; Slider hunger,thirst;
    public void Configure(SurvivalGameManager manager,FishingLoot loot)
    {
        game=manager;fishing=loot;
        var co=new GameObject("Mobile Canvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        var c=co.GetComponent<Canvas>();c.renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=co.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);
        if(!FindObjectOfType<EventSystem>())new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
        MakeText(c.transform,"HAYATTA KALMA",new Vector2(.02f,.94f),new Vector2(.28f,.99f),26);
        hunger=MakeBar(c.transform,new Vector2(.02f,.88f),new Color(.8f,.32f,.12f));thirst=MakeBar(c.transform,new Vector2(.02f,.83f),new Color(.12f,.55f,.85f));
        prompt=MakeText(c.transform,"",new Vector2(.34f,.72f),new Vector2(.66f,.8f),28);
        MakeButton(c.transform,"ENVANTER",new Vector2(.84f,.9f),new Vector2(.98f,.98f),ToggleInventory);
        MakeButton(c.transform,"OLTA AT",new Vector2(.84f,.12f),new Vector2(.98f,.23f),Cast);
        MakeButton(c.transform,"AL",new Vector2(.68f,.12f),new Vector2(.82f,.23f),Collect);
        MakeButton(c.transform,"YE",new Vector2(.02f,.1f),new Vector2(.13f,.2f),()=>game.UseFood());
        MakeButton(c.transform,"İÇ",new Vector2(.15f,.1f),new Vector2(.26f,.2f),()=>game.Drink());
        var joyArea=new GameObject("Touch Joystick",typeof(Image),typeof(MobileJoystick));joyArea.transform.SetParent(c.transform,false);
        var jr=joyArea.GetComponent<RectTransform>();jr.anchorMin=new Vector2(.035f,.22f);jr.anchorMax=new Vector2(.22f,.55f);jr.offsetMin=Vector2.zero;jr.offsetMax=Vector2.zero;
        joyArea.GetComponent<Image>().color=new Color(.8f,.85f,.9f,.18f);
        var knob=new GameObject("Joystick Handle",typeof(Image));knob.transform.SetParent(joyArea.transform,false);
        var kr=knob.GetComponent<RectTransform>();kr.anchorMin=new Vector2(.5f,.5f);kr.anchorMax=new Vector2(.5f,.5f);kr.sizeDelta=new Vector2(95,95);
        knob.GetComponent<Image>().color=new Color(.85f,.9f,1f,.55f);
        var joystick=joyArea.GetComponent<MobileJoystick>();joystick.SetHandle(kr);
        var playerControl=game.Player?game.Player.GetComponent<ThirdPersonRaftController>():null;
        joystick.OnValueChanged=value=>{if(playerControl)playerControl.SetMobileMove(value);};
        inventoryPanel=new GameObject("Inventory Panel",typeof(Image));inventoryPanel.transform.SetParent(c.transform,false);
        var p=inventoryPanel.GetComponent<RectTransform>();p.anchorMin=new Vector2(.28f,.15f);p.anchorMax=new Vector2(.72f,.86f);p.offsetMin=Vector2.zero;p.offsetMax=Vector2.zero;
        inventoryPanel.GetComponent<Image>().color=new Color(.18f,.105f,.055f,.97f);
        inventoryText=MakeText(inventoryPanel.transform,"",new Vector2(.04f,.12f),new Vector2(.96f,.95f),25);inventoryText.alignment=TextAnchor.UpperLeft;
        MakeButton(inventoryPanel.transform,"SAL GELİŞTİR",new Vector2(.36f,.01f),new Vector2(.72f,.12f),CraftUpgrade);
        MakeButton(inventoryPanel.transform,"KAPAT",new Vector2(.75f,.01f),new Vector2(.98f,.12f),ToggleInventory);inventoryPanel.SetActive(false);
    }
    Slider MakeBar(Transform parent,Vector2 a,Color color)
    {
        var go=new GameObject("Status Bar",typeof(Slider),typeof(Image));go.transform.SetParent(parent,false);
        var r=go.GetComponent<RectTransform>();r.anchorMin=a;r.anchorMax=a+new Vector2(.22f,.035f);r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;
        var s=go.GetComponent<Slider>();s.minValue=0;s.maxValue=100;
        var fill=new GameObject("Fill",typeof(Image));fill.transform.SetParent(go.transform,false);var fr=fill.GetComponent<RectTransform>();fr.anchorMin=Vector2.zero;fr.anchorMax=Vector2.one;fr.offsetMin=Vector2.zero;fr.offsetMax=Vector2.zero;fill.GetComponent<Image>().color=color;s.fillRect=fr;return s;
    }
    Text MakeText(Transform parent,string value,Vector2 min,Vector2 max,int size)
    {
        var go=new GameObject("Text",typeof(Text));go.transform.SetParent(parent,false);var r=go.GetComponent<RectTransform>();r.anchorMin=min;r.anchorMax=max;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;
        var t=go.GetComponent<Text>();t.text=value;t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");t.fontSize=size;t.color=Color.white;t.alignment=TextAnchor.MiddleCenter;return t;
    }
    void MakeButton(Transform parent,string label,Vector2 min,Vector2 max,UnityEngine.Events.UnityAction action)
    {
        var go=new GameObject(label+" Button",typeof(Image),typeof(Button));go.transform.SetParent(parent,false);var r=go.GetComponent<RectTransform>();r.anchorMin=min;r.anchorMax=max;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;
        go.GetComponent<Image>().color=new Color(.31f,.19f,.1f,.96f);go.GetComponent<Button>().onClick.AddListener(action);var t=MakeText(go.transform,label,Vector2.zero,Vector2.one,22);t.fontStyle=FontStyle.Bold;
    }
    void ToggleInventory(){inventoryPanel.SetActive(!inventoryPanel.activeSelf);RefreshInventory();}
    void RefreshInventory(){string s="ENVANTER • 15 SLOT\n\n";for(int i=0;i<15;i++){var slot=game.Inventory.Slots[i];s+=(i+1).ToString("00")+"   "+(slot==null?"—":slot.itemId+" x"+slot.amount)+"\n";}s+="\nÜRETİM TARİFLERİ\n3 Odun + 2 Hurda → Sal Güçlendirmesi\n1 Odun + 2 Plastik → Olta";inventoryText.text=s;}
    void CraftUpgrade(){prompt.text=game.CraftRaftUpgrade()?"Sal güçlendirildi!":"3 odun ve 2 hurda gerekli.";}\n    void Cast(){fishing.CastFishingLine();prompt.text="Olta atıldı...";}
    void Collect(){if(fishing.IsReadyToCollect){fishing.Collect();prompt.text="Eşya toplandı!";}else prompt.text="Eşya yaklaşınca AL'ya bas!";}
    void Update(){if(!game)return;hunger.value=game.Hunger;thirst.value=game.Thirst;if(inventoryPanel.activeSelf)RefreshInventory();if(fishing.IsReadyToCollect)prompt.text="ŞİMDİ AL!";}
}