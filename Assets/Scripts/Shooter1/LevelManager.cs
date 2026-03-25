using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class LevelManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI bulletMagazine;
    [SerializeField] TextMeshProUGUI totalbullets;
    [SerializeField] private Volume volume;

    private Vignette vignette;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        volume.profile.TryGet(out vignette);

        UpdateBullets();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateBullets()
    {

        bulletMagazine.text = GameManager.instance.GetGameData.Weapons[GameManager.instance.GetGameData.WeaponIndex].MagazineBullets;
        totalbullets.text = GameManager.instance.GetGameData.Weapons[GameManager.instance.GetGameData.WeaponIndex].TotalBullets;
    }

    public void UpdateLifes()
    {
        float percentage = 1 - (GameManager.instance.GetGameData.CurrentLife / GameManager.instance.GetGameData.Maxhealth);

        vignette.intensity.value = percentage/2;
    }
}
