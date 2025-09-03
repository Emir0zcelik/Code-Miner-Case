using UnityEngine;
using TMPro;
using SK.GeolocatorWebGL.Models;
using UnityEditor.PackageManager;

namespace SK.GeolocatorWebGL.Examples
{
    public class GPSManager : MonoBehaviour
    {
        public GeolocationText Text;

        private void Start()
        {
            InvokeRepeating(nameof(UpdateGPS), 0f, 3f);
        }

        private void UpdateGPS()
        {
            var options = new PositionOptions
            {
                enableHighAccuracy = true,
                timeout = 5000,
                maximumAge = 0
            };

            SK_Geolocator.GetCurrentLocation(
            (position) =>
            {
                double latitude = position.coords.latitude;
                double longitude = position.coords.longitude;

                Text.UpdateText(position);
            },
            (error) => Text.UpdateText(error),
            options);
        }

    }
}