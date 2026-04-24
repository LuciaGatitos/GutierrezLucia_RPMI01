using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [Header("Stats del jugador")]
    [SerializeField] int lives = 3;
    [SerializeField, Range(0, 100)] int shield = 100;
    [SerializeField] bool enableDebugLogs = true;

    const int MaxShield = 100;
    bool isAlive = true;

    void Start()
    {
        if (enableDebugLogs)
            Debug.Log($"COMIENZA EL JUEGO. Tienes {lives} vidas y {shield} de escudo.");
    }

    void Update()
    {
        if (!isAlive) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Impacto();
        }
    }

    void Impacto()
    {
        int damage = Random.Range(1, 100);

        if (enableDebugLogs) Debug.Log($"Impacto: {damage}");

        if (damage > shield)
        {
            // El daño supera el escudo: pierdes una vida y se restablece el escudo
            lives--;
            if (enableDebugLogs) Debug.Log($"Pierdes una vida. Vidas restantes: {lives}");

            if (lives <= 0)
            {
                Die();
                return;
            }

            shield = MaxShield;
            if (enableDebugLogs) Debug.Log("Escudo restablecido a 100");
        }
        else
        {
            // El escudo absorbe el daño
            shield -= damage;
            if (enableDebugLogs) Debug.Log($"Escudo restante: {shield}");
        }
    }

    void Die()
    {
        isAlive = false;
        if (enableDebugLogs) Debug.Log("Estás muerto");
    }
}
