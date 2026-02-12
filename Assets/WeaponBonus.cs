using UnityEngine;

public class Weapon_Bonus : MonoBehaviour
{
    public PlayerMovement.WeaponType weaponToGive;
    public KeyCode pickupKey = KeyCode.E;

    private TextMesh label;
    private bool playerInside = false; 
    private PlayerMovement playerScript;

    void Start()
    {
        label = GetComponentInChildren<TextMesh>();
        if (label != null) label.text = weaponToGive.ToString();
    }

    void Update()
    {
        if (playerInside && Input.GetKeyDown(pickupKey))
        {
            if (playerScript != null)
            {

                if (SoundManager.instance != null)
                    SoundManager.instance.PlaySFX(SoundManager.instance.bonusSound);

                playerScript.currentWeapon = weaponToGive;
                Debug.Log("Подобрано: " + weaponToGive);
                Destroy(gameObject);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
            playerScript = other.GetComponent<PlayerMovement>();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            playerScript = null;
        }
    }
}