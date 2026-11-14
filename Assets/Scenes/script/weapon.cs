using System.Collections;
using UnityEngine;

/// <summary>
/// Sistema básico de disparo por Raycast (Hitscan) en primera persona.
/// Dispara desde el centro de la cámara del jugador.
/// </summary>
public class Weapon : MonoBehaviour
{
    [Header("Parámetros del Arma")]
    [Tooltip("Daño por cada disparo")]
    public float damage = 25f;

    [Tooltip("Distancia máxima a la que llega el disparo")]
    public float range = 100f;

    [Tooltip("Cadencia de disparo (disparos por segundo)")]
    public float fireRate = 4f;

    [Header("Referencias")]
    [Tooltip("Cámara en primera persona desde donde se traza el Raycast")]
    public Camera fpsCamera;

    [Header("Efectos Visuales y Sonido (Opcionales)")]
    [Tooltip("Mostrar rayo láser visible en la ventana Game al disparar")]
    public bool showLaserBeam = true;

    [Tooltip("Sistema de partículas del fogonazo en la boca del cañón")]
    public ParticleSystem muzzleFlash;

    [Tooltip("Prefab del efecto de impacto cuando la bala choca con una superficie")]
    public GameObject impactEffect;

    [Tooltip("Sonido de disparo")]
    public AudioSource shootAudio;

    private float nextTimeToFire = 0f;
    private Vector3 initialLocalPos;
    private LineRenderer laserLine;

    void Start()
    {
        initialLocalPos = transform.localPosition;

        // Si no se asignó la cámara manualmente, intentar encontrar la cámara principal o en el padre
        if (fpsCamera == null)
        {
            fpsCamera = Camera.main;
            if (fpsCamera == null)
            {
                fpsCamera = GetComponentInParent<Camera>();
            }
        }

        // Configurar un LineRenderer automático para que el disparo se vea en la vista Game
        laserLine = GetComponent<LineRenderer>();
        if (laserLine == null)
        {
            laserLine = gameObject.AddComponent<LineRenderer>();
        }
        laserLine.startWidth = 0.02f;
        laserLine.endWidth = 0.02f;
        laserLine.material = new Material(Shader.Find("Sprites/Default"));
        laserLine.startColor = Color.yellow;
        laserLine.endColor = Color.red;
        laserLine.enabled = false;
    }

    void Update()
    {
        // Regresar suavemente el arma a su posición original tras el retroceso
        transform.localPosition = Vector3.Lerp(transform.localPosition, initialLocalPos, Time.deltaTime * 12f);

        // Disparar con Click Izquierdo del ratón respetando el tiempo entre disparos
        if ((Input.GetMouseButton(0) || Input.GetButton("Fire1")) && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + (1f / fireRate);
            Shoot();
        }
    }

    void Shoot()
    {
        if (fpsCamera == null)
        {
            Debug.LogWarning("Weapon: No se encontró ninguna Cámara asignada.");
            return;
        }

        // Pequeño retroceso visual si el script está en el cubo del arma
        if (transform != fpsCamera.transform)
        {
            transform.localPosition = initialLocalPos - new Vector3(0f, 0f, 0.06f);
        }

        // 1. Reproducir partículas de fogonazo si existen
        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }

        // 2. Reproducir sonido si existe
        if (shootAudio != null)
        {
            shootAudio.Play();
        }

        // 3. Crear el Raycast desde el centro exacto de la pantalla (punto de mira)
        Ray ray = fpsCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit hit;

        // Dibujar el rayo en la vista de escena para que los chicos puedan ver visualmente la trayectoria
        Debug.DrawRay(ray.origin, ray.direction * range, Color.green, 0.5f);

        Vector3 endPoint = ray.origin + ray.direction * range;

        // 4. Lanzar el rayo hacia adelante
        if (Physics.Raycast(ray, out hit, range))
        {
            endPoint = hit.point;
            Debug.Log($"Impacto contra: {hit.transform.name} en el puusing System.Collections;
using UnityEngine;

/// <summary>
/// Sistema básico de disparo por Raycast (Hitscan) en primera persona.
/// Dispara desde el centro de la cámara del jugador.
/// </summary>
public class Weapon : MonoBehaviour
{
    [Header("Parámetros del Arma")]
    [Tooltip("Daño por cada disparo")]
    public float damage = 25f;

    [Tooltip("Distancia máxima a la que llega el disparo")]
    public float range = 100f;

    [Tooltip("Cadencia de disparo (disparos por segundo)")]
    public float fireRate = 4f;

    [Header("Referencias")]
    [Tooltip("Cámara en primera persona desde donde se traza el Raycast")]
    public Camera fpsCamera;

    [Header("Efectos Visuales y Sonido (Opcionales)")]
    [Tooltip("Mostrar rayo láser visible en la ventana Game al disparar")]
    public bool showLaserBeam = true;

    [Tooltip("Sistema de partículas del fogonazo en la boca del cañón")]
    public ParticleSystem muzzleFlash;

    [Tooltip("Prefab del efecto de impacto cuando la bala choca con una superficie")]
    public GameObject impactEffect;

    [Tooltip("Sonido de disparo")]
    public AudioSource shootAudio;

    private float nextTimeToFire = 0f;
    private Vector3 initialLocalPos;
    private LineRenderer laserLine;

    void Start()
    {
        initialLocalPos = transform.localPosition;

        // Si no se asignó la cámara manualmente, intentar encontrar la cámara principal o en el padre
        if (fpsCamera == null)
        {
            fpsCamera = Camera.main;
            if (fpsCamera == null)
            {
                fpsCamera = GetComponentInParent<Camera>();
            }
        }

        // Configurar un LineRenderer automático para que el disparo se vea en la vista Game
        laserLine = GetComponent<LineRenderer>();
        if (laserLine == null)
        {
            laserLine = gameObject.AddComponent<LineRenderer>();
        }
        laserLine.startWidth = 0.02f;
        laserLine.endWidth = 0.02f;
        laserLine.material = new Material(Shader.Find("Sprites/Default"));
        laserLine.startColor = Color.yellow;
        laserLine.endColor = Color.red;
        laserLine.enabled = false;
    }

    void Update()
    {
        // Regresar suavemente el arma a su posición original tras el retroceso
        transform.localPosition = Vector3.Lerp(transform.localPosition, initialLocalPos, Time.deltaTime * 12f);

        // Disparar con Click Izquierdo del ratón respetando el tiempo entre disparos
        if ((Input.GetMouseButton(0) || Input.GetButton("Fire1")) && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + (1f / fireRate);
            Shoot();
        }
    }

    void Shoot()
    {
        if (fpsCamera == null)
        {
            Debug.LogWarning("Weapon: No se encontró ninguna Cámara asignada.");
            return;
        }

        // Pequeño retroceso visual si el script está en el cubo del arma
        if (transform != fpsCamera.transform)
        {
            transform.localPosition = initialLocalPos - new Vector3(0f, 0f, 0.06f);
        }

        // 1. Reproducir partículas de fogonazo si existen
        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }
// 2. Reproducir sonido si existe
        if (shootAudio != null)
        {
            shootAudio.Play();
        }

        // 3. Crear el Raycast desde el centro exacto de la pantalla (punto de mira)
        Ray ray = fpsCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit hit;

        // Dibujar el rayo en la vista de escena para que los chicos puedan ver visualmente la trayectoria
        Debug.DrawRay(ray.origin, ray.direction * range, Color.green, 0.5f);

        Vector3 endPoint = ray.origin + ray.direction * range;

        // 4. Lanzar el rayo hacia adelante
        if (Physics.Raycast(ray, out hit, range))
        {
            endPoint = hit.point;
            Debug.Log($"Impacto contra: {hit.transform.name} en el punto {hit.point}");

            // Verificar si el objeto impactado tiene el componente Target
            Target target = hit.transform.GetComponent<Target>();
            if (target != null)
            {
                target.TakeDamage(damage);
            }

            // Si el objeto tiene Rigidbody (físicas), aplicarle un empujón por el impacto
            if (hit.rigidbody != null)
            {
                hit.rigidbody.AddForce(-hit.normal * 150f);
            }

            // 5. Instanciar el efecto de impacto en la superficie (polvo, chispas)
            if (impactEffect != null)
            {
                GameObject impactGO = Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
                // Destruir el efecto después de 2 segundos para no saturar memoria
                Destroy(impactGO, 2f);
            }
            else
            {
                // Crear una chispa/esfera temporal automática si no hay prefab asignado
                SpawnDefaultImpactMarker(hit.point);
            }
        }

        // Mostrar el trazo láser en la pantalla de juego
        if (showLaserBeam && laserLine != null)
        {
            StartCoroutine(ShowLaserRoutine(transform.position, endPoint));
        }
    }

    private IEnumerator ShowLaserRoutine(Vector3 start, Vector3 end)
    {
        laserLine.SetPosition(0, start);
        laserLine.SetPosition(1, end);
        laserLine.enabled = true;
        yield return new WaitForSeconds(0.05f);
        laserLine.enabled = false;
    }

    private void SpawnDefaultImpactMarker(Vector3 point)
    {
        GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(marker.GetComponent<Collider>());
        marker.transform.position = point;
        marker.transform.localScale = Vector3.one * 0.12f;
        Renderer r = marker.GetComponent<Renderer>();
        if (r != null)
        {
            r.material.color = Color.yellow;
        }
        Destroy(marker, 0.25f);
    }
}