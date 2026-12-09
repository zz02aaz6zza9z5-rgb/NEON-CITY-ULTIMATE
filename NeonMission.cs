using UnityEngine;

public class NeonMission : MonoBehaviour
{
    bool completed;
    void Update()
    {
        transform.Rotate(0, 45f * Time.deltaTime, 0);
        var player = GameObject.FindGameObjectWithTag("Player");
        if (!completed && player && Vector3.Distance(player.transform.position, transform.position) < 3f)
        {
            completed = true;
            NeonHud.AddMoney(250);
            gameObject.SetActive(false);
        }
    }
}
