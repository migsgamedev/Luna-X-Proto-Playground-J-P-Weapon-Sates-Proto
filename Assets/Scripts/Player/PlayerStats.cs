using System.Collections;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private HealthBarControl healthBarControl;
    [SerializeField] private float maxHealth;
    private float currentHealth;

    [Header("Flash")]
    [SerializeField] private float flashDuration;
    [SerializeField, Range(0, 1)] private float flashStrength;
    [SerializeField] private Color flashCol;
    [SerializeField] private Material flashMaterial;
    private Material defaultMaterial;
    private SpriteRenderer spriteRenderer;
    private bool canTakeDamage = true;

    [Header("StatsColliders")]
    [SerializeField] private Collider2D standingStatsCol;
    [SerializeField] private Collider2D crouchStatsCol;
    private Collider2D currentStatsCol;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        healthBarControl.SetSliderValue(currentHealth, maxHealth);
        spriteRenderer = GetComponentInParent<SpriteRenderer>();
        defaultMaterial = spriteRenderer.material;
    }

    public void DamagePlayer(float damage)
    {
        if(canTakeDamage == false)
        {
            return;
        }
        currentHealth -= damage;
        healthBarControl.SetSliderValue(currentHealth, maxHealth);
        StartCoroutine(Flash());
        if(currentHealth <= 0)
        {
            if(player.stateMachine.currentState != PlayerStates.State.Knockback)
            {
                player.stateMachine.ChangeState(PlayerStates.State.Dead);
            }
           
        }
    }
    private IEnumerator Flash()
    {
        canTakeDamage = false;
        spriteRenderer.material = flashMaterial;
        flashMaterial.SetColor("_FlashColor", flashCol);
        flashMaterial.SetFloat("_FlashAmount",flashStrength);
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.material = defaultMaterial;
        if(currentHealth > 0)
        {
            canTakeDamage = true;
        }
            
    }

    public void EnableStatsStandCol()
    {
        if(currentHealth <= 0)
        {
            return ;
        }
        crouchStatsCol.enabled = false;
        standingStatsCol.enabled = true;
        currentStatsCol = standingStatsCol;
    }

    public void EnableStatsCrouchCol()
    {
        if(currentHealth <= 0)
        {
            return ;
        }
        standingStatsCol.enabled=false;
        crouchStatsCol.enabled = true;
        currentStatsCol = crouchStatsCol;
    }

    public void DisableDamage()
    {
        canTakeDamage=false;
    }

    public void EnableDamage()
    {
        canTakeDamage=true;
    }

    public bool GetCanTakeDamage()
    {
        return canTakeDamage;
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }
}
