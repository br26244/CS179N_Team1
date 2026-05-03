using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ShopManager : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text weaponNameText;
    public TMP_Text priceText;
    public TMP_Text placeholderText;
    public Button buyButton;

    private WeaponData selectedWeapon;

    public Transform previewSpawnPoint;
    private GameObject currentPreviewModel;

    void Start()
    {
        buyButton.interactable = false;
        weaponNameText.text = "";
        priceText.text = "";
    }

    public void SelectWeapon(WeaponData weapon)
    {
        selectedWeapon = weapon;

        placeholderText.text = "";

        weaponNameText.text = weapon.weaponName;

        if (InventoryManager.Instance.ownedWeapons.Contains(weapon))
        {
            priceText.text = "Owned";
            buyButton.interactable = false;
        }
        else
        {
            priceText.text = "$" + weapon.cost;
            buyButton.interactable = true;
        }

        

        if (currentPreviewModel != null)
        {
            Destroy(currentPreviewModel);
        }

        if (weapon.modelPrefab != null)
        {
            currentPreviewModel = Instantiate(weapon.modelPrefab,previewSpawnPoint);
            currentPreviewModel.transform.localPosition = weapon.previewPositionOffset;
            currentPreviewModel.transform.localRotation = Quaternion.identity;
            currentPreviewModel.transform.localScale = weapon.previewScale;
        }
        
    }

    public void BuyWeapon()
    {
        bool success = InventoryManager.Instance.BuyWeapon(selectedWeapon);

        if (success)
        {
            Debug.Log("Purchased: " + selectedWeapon.weaponName);
            priceText.text = "Owned";
        }
        else
        {
            Debug.Log("Purchase failed");
        }
    }

    public void LeaveShop()
    {
        SceneManager.LoadScene(1); // loads SampleScene
    }
}