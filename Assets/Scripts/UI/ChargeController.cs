using UnityEngine;
using UnityEngine.UI;

public class ChargeController : MonoBehaviour
{
    public Image chargeUI;
    [Range(0, 100)]
    public float charge = 0f;    

    private Vector3 originalScale;

    void Start()
    {
        if (chargeUI == null)
        {
            Debug.LogError("Charge UI Image is not assigned!");
            return;
        }

        // Store the original scale of the image
        originalScale = chargeUI.rectTransform.localScale;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            charge += 50f * Time.deltaTime;
        }
        else
        {
            charge -= 30f * Time.deltaTime;
        }

        charge = Mathf.Clamp(charge, 0f, 100f);

        UpdateChargeUI();
    }

    public void SetCharge(float chargeLevel)
    {
        if (chargeLevel < 0 || chargeLevel > 100)
        {
            Debug.LogError("Invalid charge level");
            return;
        }

        charge = chargeLevel;
        UpdateChargeUI();
    }

    void UpdateChargeUI()
    {
        if (chargeUI == null) return;

        float scaleX = charge / 100f;
        chargeUI.rectTransform.localScale = new Vector3(scaleX * originalScale.x, originalScale.y, originalScale.z);
    }
}