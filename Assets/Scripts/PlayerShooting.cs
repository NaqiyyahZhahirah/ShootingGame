using UnityEngine;
using UnityEngine.InputSystem; // Wajib karena pakai Input System baru

public class PlayerShooting : MonoBehaviour
{
    [Header("Referensi Wajib (Tarik dari Inspector)")]
    public Camera cam;
    public GameObject laserDot;
    public ParticleSystem muzzle;
    public AudioSource shootSound;

    [Header("Settings")]
    public float range = 100f;

    void Update()
    {
        UpdateLaserDot();
    }

    void UpdateLaserDot()
    {
        if (cam == null || laserDot == null) return;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            laserDot.SetActive(true);
            laserDot.transform.position = hit.point + (hit.normal * 0.01f);
        }
        else
        {
            laserDot.SetActive(false);
        }
    }

    public void OnShoot(InputValue value)
    {
        if (value.isPressed)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (cam == null) return;

        if (shootSound) shootSound.Play();
        if (muzzle) muzzle.Play();

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            if (hit.collider.CompareTag("Target"))
            {
                Destroy(hit.collider.gameObject);
                Debug.Log("Target Hancur!");
            }
        }
    }
}