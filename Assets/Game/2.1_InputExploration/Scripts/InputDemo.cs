using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Windows.WebCam;

namespace Game
{
    public class InputDemo : MonoBehaviour
    {
        public enum DemoModesEnum
        {
            Touch = 0,
            Motion = 1,
            Sensors = 2
        }

        [Header("Touch Mode")]
        [SerializeField] private GameObject touchModeContainer;
        [SerializeField] private TMP_Text touchCountText;
        [SerializeField] private RectTransform[] touchCircles;

        [Header("Motion Mode")]
        [SerializeField] private GameObject motionModeContainer;
        [SerializeField] private Slider motionSliderX;
        [SerializeField] private Slider motionSliderY;
        [SerializeField] private Slider motionSliderZ;
        [SerializeField] private RectTransform motionPhoneRect;
        private UnityEngine.Gyroscope gyroscope;

        [Header("Sensors")]
		[SerializeField] private GameObject sensorsModeContainer;
		[SerializeReference] private RectTransform compassRect;
        [SerializeField] private TMP_Text proxDistanceText;
        [SerializeField] private TMP_Text locationText;
        [SerializeField] private RawImage cameraImage;
        private ProximitySensor proxSensor;
        private AmbientTemperatureSensor tempSensor;
        private bool locationSet;
        private WebCamTexture camTexture;
        private int cameraIndex;
        private WebCamDevice[] cams;

        private DemoModesEnum activeMode;

		private void Start()
		{
            SetMode(0);
		}

		public void SetMode(int mode)
        {
            activeMode = (DemoModesEnum)mode;
            Debug.Log("Demo mode set to: " + activeMode);
            switch (activeMode)
            {
                case DemoModesEnum.Touch:
                    InitTouchMode(); break;
                case DemoModesEnum.Motion:
                    InitMotionMode();break;
                 case DemoModesEnum.Sensors:
                    InitSensors();break;
            }
        }

        private void Update()
		{
            switch (activeMode)
            {
                case DemoModesEnum.Touch:
                    UpdateTouchMode(); break;
                case DemoModesEnum.Motion:
                    UpdateMotionMode(); break;
                case DemoModesEnum.Sensors:
                    UpdateSensors();break;
            }
		}

		private void InitTouchMode()
		{
            motionModeContainer.SetActive(false);
			sensorsModeContainer.SetActive(false);
			touchModeContainer.SetActive(true);
		}

		private void InitMotionMode()
		{
			touchModeContainer.SetActive(false);
			sensorsModeContainer.SetActive(false);
			motionModeContainer.SetActive(true);
            if (SystemInfo.supportsGyroscope)
            {
                gyroscope = Input.gyro;
                gyroscope.enabled = true;
            }
            else
            {
                Debug.Log("System does not support gyroscope!");
            }
		}

        private void InitSensors()
        {
			touchModeContainer.SetActive(false);
			sensorsModeContainer.SetActive(true);
			motionModeContainer.SetActive(false);

            Input.compass.enabled = true;

            if (ProximitySensor.current != null)
			{
				InputSystem.EnableDevice(ProximitySensor.current);
				proxSensor = ProximitySensor.current;
			}
            else
            {
                Debug.Log("Proximity Sensor not found");
            }

			if (AmbientTemperatureSensor.current != null)
			{
				InputSystem.EnableDevice(AmbientTemperatureSensor.current);
				tempSensor = AmbientTemperatureSensor.current;
            }
            else
            {
                Debug.Log("Temperature Sensor not found");
            }

            Input.location.Start();
            locationSet = false;

			Application.RequestUserAuthorization(UserAuthorization.WebCam);
            cams = WebCamTexture.devices;
            cameraIndex = 0;
            camTexture = new WebCamTexture(
				cams[cameraIndex].name,
				1080,
                1920,
                60);
            cameraImage.texture = camTexture;
            camTexture.Play();
		}

		private void UpdateTouchMode()
        {
			touchCountText.text = $"Touch Count: {Input.touchCount}";
			for (int i = 0; i < touchCircles.Length; i++)
			{
                if (Input.touchCount <= i) break;
				touchCircles[i].position = Input.touches[i].position;
                touchCircles[i].transform.GetChild(0).GetComponent<TMP_Text>().text = Input.touches[i].phase.ToString();
			}
		}

        private void UpdateMotionMode()
        {
            motionSliderX.value = Mathf.Lerp(motionSliderX.value, Input.acceleration.x, Time.deltaTime * 15);
			motionSliderY.value = Mathf.Lerp(motionSliderY.value, Input.acceleration.y, Time.deltaTime * 15);
			motionSliderZ.value = Mathf.Lerp(motionSliderZ.value, Input.acceleration.z, Time.deltaTime * 15);
            motionPhoneRect.rotation = gyroscope.attitude;
		}

        private void UpdateSensors()
        {
			compassRect.rotation = Quaternion.Lerp( compassRect.rotation, Quaternion.Euler(0, 0, Input.compass.magneticHeading), Time.deltaTime * 3f);
            if(proxSensor!=null) proxDistanceText.text = proxSensor.distance.ReadValue().ToString();

            if (Input.location.status == LocationServiceStatus.Running && !locationSet)
            {
                locationText.text = $"Lat: {Input.location.lastData.latitude + Random.Range(-0.3f,0.3f)} \nLon:  {Input.location.lastData.longitude + Random.Range(-0.3f, 0.3f)}";
                locationSet = true ;
            }
            else if(Input.location.status != LocationServiceStatus.Running) 
            {
                locationText.text = "Looking for location...";
            }
        }

        public void NextCameraButton()
        {
            cameraIndex++;
			if (cameraIndex >= cams.Length)
			{
                cameraIndex = 0;
			}
			camTexture = new WebCamTexture(
            cams[cameraIndex].name,
				1080,
				1920,
				60);
			cameraImage.texture = camTexture;
			camTexture.Play();


            
            
		}
	}
}