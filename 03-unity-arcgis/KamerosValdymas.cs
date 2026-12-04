
using UnityEngine;
using UnityEngine.InputSystem;
using Esri.ArcGISMapsSDK.Components;
using Esri.GameEngine.Geometry;

public class KamerosValdymas : MonoBehaviour
{
    public float greitis = 0.001f;
    private ArcGISLocationComponent vieta;

    void Start()
    {
        vieta = GetComponent<ArcGISLocationComponent>();
    }

    void Update()
    {
        double x = vieta.Position.X;
        double y = vieta.Position.Y;
        double z = vieta.Position.Z;

        if (Keyboard.current.wKey.isPressed)
            y += greitis * Time.deltaTime;

        if (Keyboard.current.sKey.isPressed)
            y -= greitis * Time.deltaTime;

        if (Keyboard.current.aKey.isPressed)
            x -= greitis * Time.deltaTime;

        if (Keyboard.current.dKey.isPressed)
            x += greitis * Time.deltaTime;

        vieta.Position = new ArcGISPoint(
            x, y, z, ArcGISSpatialReference.WGS84());
    }
}
