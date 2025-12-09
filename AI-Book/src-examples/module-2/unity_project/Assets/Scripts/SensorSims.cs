using UnityEngine;
using Unity.Robotics.ROSTCPConnector;
using RosMessageTypes.Sensor; // Example message types, adjust as needed

public class SensorSims : MonoBehaviour
{
    ROSConnection ros;

    // LiDAR Simulation
    public float lidarRange = 10.0f;
    public int numLidarBeams = 360;
    public float lidarUpdateRate = 1.0f;
    private float nextLidarUpdateTime = 0.0f;
    public string lidarTopic = "/lidar/points";

    // Depth Camera Simulation
    public float depthUpdateRate = 1.0f;
    private float nextDepthUpdateTime = 0.0f;
    public string depthTopic = "/camera/depth/image_raw";

    // IMU Simulation
    public float imuUpdateRate = 1.0f;
    private float nextImuUpdateTime = 0.0f;
    public string imuTopic = "/imu/data";


    void Start()
    {
        ros = ROSConnection.instance;

        // Register publishers
        ros.RegisterPublisher<LaserScanMsg>(lidarTopic);
        ros.RegisterPublisher<ImageMsg>(depthTopic);
        ros.RegisterPublisher<ImuMsg>(imuTopic);
    }

    void Update()
    {
        SimulateLidar();
        SimulateDepthCamera();
        SimulateIMU();
    }

    void SimulateLidar()
    {
        if (Time.time >= nextLidarUpdateTime)
        {
            nextLidarUpdateTime = Time.time + 1.0f / lidarUpdateRate;

            LaserScanMsg lidarMsg = new LaserScanMsg();
            lidarMsg.header.stamp = ROSConnection.instance.TimeNow();
            lidarMsg.header.frame_id = "lidar_link";
            lidarMsg.angle_min = -Mathf.PI;
            lidarMsg.angle_max = Mathf.PI;
            lidarMsg.angle_increment = (2 * Mathf.PI) / numLidarBeams;
            lidarMsg.range_min = 0.1f;
            lidarMsg.range_max = lidarRange;

            float[] ranges = new float[numLidarBeams];
            for (int i = 0; i < numLidarBeams; i++)
            {
                // Simple example: all ranges are max range for now
                ranges[i] = lidarRange;
            }
            lidarMsg.ranges = ranges;

            ros.Publish(lidarTopic, lidarMsg);
            // Debug.Log("Published LiDAR data");
        }
    }

    void SimulateDepthCamera()
    {
        if (Time.time >= nextDepthUpdateTime)
        {
            nextDepthUpdateTime = Time.time + 1.0f / depthUpdateRate;

            ImageMsg depthMsg = new ImageMsg();
            depthMsg.header.stamp = ROSConnection.instance.TimeNow();
            depthMsg.header.frame_id = "camera_depth_frame";
            depthMsg.width = 640;
            depthMsg.height = 480;
            depthMsg.encoding = "16UC1"; // 16-bit unsigned integer, depth in mm
            depthMsg.is_bigendian = 0;
            depthMsg.step = (uint)(depthMsg.width * 2); // 2 bytes per pixel

            // Simple example: fill with dummy depth data
            byte[] depthData = new byte[depthMsg.height * depthMsg.step];
            // You would populate this with actual depth data from Unity's rendering pipeline
            depthMsg.data = depthData;

            ros.Publish(depthTopic, depthMsg);
            // Debug.Log("Published Depth data");
        }
    }

    void SimulateIMU()
    {
        if (Time.time >= nextImuUpdateTime)
        {
            nextImuUpdateTime = Time.time + 1.0f / imuUpdateRate;

            ImuMsg imuMsg = new ImuMsg();
            imuMsg.header.stamp = ROSConnection.instance.TimeNow();
            imuMsg.header.frame_id = "imu_link";

            // Simple example: populate with dummy orientation, angular velocity, linear acceleration
            imuMsg.orientation.x = 0.0;
            imuMsg.orientation.y = 0.0;
            imuMsg.orientation.z = 0.0;
            imuMsg.orientation.w = 1.0;

            imuMsg.angular_velocity.x = 0.0;
            imuMsg.angular_velocity.y = 0.0;
            imuMsg.angular_velocity.z = 0.0;

            imuMsg.linear_acceleration.x = 0.0;
            imuMsg.linear_acceleration.y = 0.0;
            imuMsg.linear_acceleration.z = 9.81; // Gravity

            ros.Publish(imuTopic, imuMsg);
            // Debug.Log("Published IMU data");
        }
    }
}
