using UnityEngine;

public class HoldButtonDemo : MonoBehaviour
{
    public HoldButton holdButton;
    public Transform demoObject;

    public float maxCharge = 3f;
    public float spinSpeed = 100f;

    float charge;
    Renderer rend;

    void Start()
    {
        rend = demoObject.GetComponent<Renderer>();
    }

    void Update()
    {
        if (holdButton.IsPressed)
        {
            Charge();
        }
        else
        {
            Release();
        }

        Spin();
    }

    void Charge()
    {
        charge += Time.deltaTime;
        charge = Mathf.Clamp(charge, 0, maxCharge);

        float scale = 1f + charge;
        demoObject.localScale = new Vector3(scale, scale, scale);

        float colorValue = charge / maxCharge;
        rend.material.color = Color.Lerp(Color.blue, Color.red, colorValue);
    }

    void Release()
    {
        charge = Mathf.Lerp(charge, 0, Time.deltaTime * 5f);

        float scale = 1f + charge;
        demoObject.localScale = new Vector3(scale, scale, scale);

        float colorValue = charge / maxCharge;
        rend.material.color = Color.Lerp(Color.blue, Color.red, colorValue);
    }

    void Spin()
    {
        float speed = spinSpeed + charge * 300f;
        demoObject.Rotate(Vector3.up * speed * Time.deltaTime);
    }
}