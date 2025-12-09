using UnityEngine;
using Unity.Robotics.ROSTCPConnector;
using RosMessageTypes.Std; // Example message type, adjust as needed

public class ROSTCPConnector : MonoBehaviour
{
    ROSConnection ros;
    public string rosIP = "127.0.0.1";
    public int rosPort = 10000;

    void Start()
    {
        ros = ROSConnection.instance;
        ros.ROSIPAddress = rosIP;
        ros.RosPort = rosPort;
        ros.Connect();

        // Example: Register a publisher
        // ros.RegisterPublisher<StringMsg>("unity_chatter");

        // Example: Subscribe to a topic
        // ros.Subscribe<StringMsg>("ros_chatter", ReceiveRosMessage);
    }

    void ReceiveRosMessage(StringMsg rosMessage)
    {
        Debug.Log("Received ROS Message: " + rosMessage.data);
    }

    void Update()
    {
        // Example: Publish a message every frame
        // StringMsg unity_msg = new StringMsg("Hello from Unity! " + Time.frameCount);
        // ros.Publish("unity_chatter", unity_msg);
    }
}
