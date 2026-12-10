
using UnityEngine;

public class WeaponOrbit : MonoBehaviour
{
    public Transform weapon;
    public float radius = 1.2f;
    public float rotationSpeed = 120f;

    private float angle = 0f;

    void Update()
    {
        if (weapon == null)
            return;

        angle += rotationSpeed * Time.deltaTime;

        float radian = angle * Mathf.Deg2Rad;

        float x = Mathf.Cos(radian) * radius;
        float y = Mathf.Sin(radian) * radius;

        weapon.localPosition = new Vector3(x, y, 0);
    }
}
