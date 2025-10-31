using UnityEngine;

public class TriggerAttack : MonoBehaviour
{
    public GameObject HandObj;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(HandObj == null)
        {
            HandObj = transform.GetChild(0).gameObject;
        }
    }

    public void ActivateHitbox()
    {
        HandObj.GetComponent<Weapons>().EnableHitbox();
    }

    public void DeactivateHitbox()
    {
        HandObj.GetComponent<Weapons>().DisableHitbox();
    }
}
