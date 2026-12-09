using UnityEngine;
using UnityEngine.UI;

public class NeonHud : MonoBehaviour
{
    static int money = 500;
    static int wanted = 0;
    Text status;

    public void Build(Transform parent)
    {
        var panel = new GameObject("Status").AddComponent<Text>();
        panel.transform.SetParent(parent, false);
        panel.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        panel.fontSize = 30;
        panel.color = Color.white;
        panel.alignment = TextAnchor.UpperLeft;
        var rt = panel.rectTransform;
        rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1); rt.anchoredPosition = new Vector2(24, -24);
        rt.sizeDelta = new Vector2(700, 150);
        status = panel;
        Refresh();
    }

    void Update() { Refresh(); }
    public static void AddMoney(int amount) { money += amount; }
    public static void AddWanted() { wanted = Mathf.Min(5, wanted + 1); }
    void Refresh()
    {
        if (status) status.text = "NEON CITY  |  $" + money + "\nROZYSK: " + new string('★', wanted) + new string('☆', 5 - wanted);
    }
}
