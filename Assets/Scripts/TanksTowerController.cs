using UnityEngine;

public class TanksTowerController : MonoBehaviour
{
 public GameObject bullet;
 // Prefab da bala a instanciar ao disparar.
public GameObject turret;
// Referencia ao obxecto que representa o canón (usado para posicionar a bala).
public Transform turretBase;
// Transform base do canón (usado para definir a dirección forward do disparo e rotación local).
public Transform tankPlayer; // Tanque del jugador
private float speed = 25.0f; // velocidade inicial da bala (unidades/segundo)
static float cadence = 0.3f;
float delay = cadence; 
 public float towerRange = 50f;

    void Update()
    {
        
        delay-=Time.deltaTime;

        Vector3 towardTankPayer = tankPlayer.position - turretBase.position;

        if (towardTankPayer.magnitude > towerRange) return;

        towardTankPayer.y = 0f;
        turretBase.rotation = Quaternion.LookRotation(-towardTankPayer); 
        // -towardTankPlayer -> el cañon de la torreta apunta al eje z negativo

        float? angle = CalculateAngle(true);

        if (angle.HasValue)
        {
            Debug.Log(angle.Value.ToString());
            turret.transform.localRotation = Quaternion.Euler(angle.Value, 0f, 0f);
        }

        if (delay <= 0.0f) {
            CreateBullet();
            delay = cadence;
        }
    }

        // Calcula o ángulo de disparo (en graos) necesario para alcanzar o obxectivo.
        // Usa a ecuación balística con velocidade inicial `speed` e gravidade fixa.
        // Se non hai solución real (baixo a raíz cadrada negativa), devolve null.
    float? CalculateAngle(bool low) {
        //Debug.Log("TankPlayerPos: "+ tankPlayer.transform.position.ToString() + " ,turretBasePsos: "+ turretBase.position);

        Vector3 targetDir = tankPlayer.transform.position - turretBase.position;
        float y = targetDir.y; // altura relativa
        targetDir.y = 0.0f;
        float x = targetDir.magnitude - 1.0f; // distancia horizontal (axustada substraendo 1)
        float gravity = 9.8f;
        float speedSqr = speed * speed;
        float underTheSqrRoot = (speedSqr * speedSqr) - gravity * (gravity * x * x + 2 * y * speedSqr);

        if (underTheSqrRoot >= 0.0f) {
            // Hai solucións reais; calculamos as dúas posibles (alta e baixa)
            float root = Mathf.Sqrt(underTheSqrRoot);
            float highAngle = speedSqr + root;
            float lowAngle = speedSqr - root;

            if (low) return (Mathf.Atan2(lowAngle, gravity * x) * Mathf.Rad2Deg); 
            //Mathf.Atan2-> Te da el ángulo de una pendiente, Mathf.Rad2Deg-> Pasa de radianes a grados
            else return (Mathf.Atan2(highAngle, gravity * x) * Mathf.Rad2Deg);
        } else
            return null;
    }

    void CreateBullet() {
    GameObject shell = Instantiate(bullet, turret.transform.position, turret.transform.rotation);
    // Asignamos a velocidade lineal inicial multiplicando a dirección forward polo valor speed.
    shell.GetComponent<Rigidbody>().linearVelocity = speed * -turret.transform.forward;
    }
}
