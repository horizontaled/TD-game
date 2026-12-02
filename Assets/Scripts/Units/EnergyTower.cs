using System.Collections;
using UnityEngine;
public class EnergyTower : MonoBehaviour
{
    public int incomeValue;
    public float interval;
    public GameObject EnergyIcon;
    public AudioClip EnergySound;
       void Start()
    {
        Debug.Log("EnergyTower");
        StartCoroutine(Interval());
    }
    IEnumerator Interval()
    {
        yield return new WaitForSeconds(interval);
        IncreaseIncome();
        StartCoroutine(Interval());
    }
    public void IncreaseIncome()
    { 
        if (EnergySound != null) AudioSource.PlayClipAtPoint(EnergySound, Camera.main.transform.position);
        Energysystem.instance.Gain(incomeValue);
        StartCoroutine(EnergyIndication());
    }  
    IEnumerator EnergyIndication()
    {
        foreach (ParticleSystem ps in gameObject.GetComponentsInChildren<ParticleSystem>())
        {
            ps.Play();
        }
        EnergyIcon.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        EnergyIcon.SetActive(false);
    }
}