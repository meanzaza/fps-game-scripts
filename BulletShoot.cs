using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletShoot : MonoBehaviour
{
    public GameObject gun;
    public GameObject bulletPrefab;
    public Transform bulletSpawnPoint;
    public float bulletForce = 20f;
    public float cooldownTime = 0.5f;
    private bool canShoot = true;
    AudioSource shootsound;

    // Muzzle flash variables
    public GameObject muzzleFlashPrefab;
    public float muzzleFlashDuration = 0.1f;

    // Camera reference to shoot toward where the camera is looking
    public Camera playerCamera;

    // Gun recoil rotation variables
    public float gunRecoilAmount = 5f; // The intensity of the gun rotation (upwards on X-axis)
    public float gunRecoilDuration = 0.1f; // How long the gun rotates upwards
    private Quaternion originalGunRotation; // Store original gun rotation for reset

    // Camera recoil rotation variables
    public float cameraRecoilAmount = 3f; // Intensity of camera rotation (upwards on X-axis)
    public float cameraRecoilDuration = 0.1f; // Duration of camera rotation
    private Quaternion originalCameraRotation; // Store original camera rotation for reset

    void Start()
    {
        shootsound = GetComponent<AudioSource>();
        originalGunRotation = gun.transform.localRotation; // Store the initial gun rotation
    }

    void Update()
    {
        originalCameraRotation = playerCamera.transform.localRotation; // Store the initial camera rotation
        if (Input.GetMouseButtonDown(0) && canShoot)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        // Play shoot sound
        shootsound.Play();

        // Raycast from the center of the camera to determine the aim point
        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;

        // Check if we hit something
        Vector3 targetPoint;
        if (Physics.Raycast(ray, out hit))
        {
            targetPoint = hit.point; // Shoot towards the hit point
        }
        else
        {
            // If we don't hit anything, shoot straight in the forward direction of the camera
            targetPoint = ray.GetPoint(1000); // Arbitrarily far away
        }

        // Calculate the direction from the bullet spawn point to the target point
        Vector3 direction = (targetPoint - bulletSpawnPoint.position).normalized;

        // Instantiate the bullet and apply force in the direction of the target
        GameObject bullet = Instantiate(bulletPrefab, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();

        // Add debug line to visualize the bullet's direction
        Debug.DrawLine(bulletSpawnPoint.position, targetPoint, Color.red, 2.0f);

        // Use direction to shoot bullet in a straight line towards the aim point
        rb.AddForce(direction * bulletForce, ForceMode.Impulse);

        // Instantiate muzzle flash
        GameObject muzzleFlash = Instantiate(muzzleFlashPrefab, bulletSpawnPoint.position, bulletSpawnPoint.rotation);

        // Destroy the muzzle flash after its duration
        Destroy(muzzleFlash, muzzleFlashDuration);

        // Set cooldown
        canShoot = false;
        Invoke("Cooldown", cooldownTime);

        // Start both gun and camera recoil rotation effects
        StartCoroutine(RecoilGunUpwards());
        StartCoroutine(RecoilCameraUpwards());
    }

    void Cooldown()
    {
        canShoot = true;
    }

    // Gun recoil rotation coroutine (upwards only)
    private IEnumerator RecoilGunUpwards()
    {
        float elapsed = 0.0f;

        while (elapsed < gunRecoilDuration)
        {
            // Rotate the gun upwards on the X-axis (positive value for upward rotation)
            Quaternion recoilRotation = Quaternion.Euler(gunRecoilAmount * (elapsed / gunRecoilDuration), 0, 0);
            gun.transform.localRotation = originalGunRotation * recoilRotation;

            elapsed += Time.deltaTime;

            yield return null;
        }

        // Reset the gun's rotation after recoil
        gun.transform.localRotation = originalGunRotation;
    }

    // Camera recoil rotation coroutine (upwards only)
    private IEnumerator RecoilCameraUpwards()
    {
        float elapsed = 0.0f;

        while (elapsed < cameraRecoilDuration)
        {
            // Rotate the camera upwards on the X-axis
            Quaternion recoilRotation = Quaternion.Euler(-cameraRecoilAmount * (elapsed / cameraRecoilDuration), 0, 0);
            playerCamera.transform.localRotation = originalCameraRotation * recoilRotation;

            elapsed += Time.deltaTime;

            yield return null;
        }

        // Reset the camera's rotation after recoil
        playerCamera.transform.localRotation = originalCameraRotation;
    }
}
