import rclpy
from rclpy.node import Node
from std_msgs.msg import String

class UnityRosNode(Node):
    def __init__(self):
        super().__init__('unity_ros_node')
        self.publisher_ = self.create_publisher(String, 'ros_chatter', 10)
        self.subscriber_ = self.create_subscription(
            String,
            'unity_chatter',
            self.listener_callback,
            10)
        self.timer_ = self.create_timer(1.0, self.timer_callback)
        self.get_logger().info('Unity ROS Node started')

    def timer_callback(self):
        msg = String()
        msg.data = 'Hello from ROS 2! ' + str(self.get_clock().now())
        self.publisher_.publish(msg)
        self.get_logger().info('Publishing: "%s"' % msg.data)

    def listener_callback(self, msg):
        self.get_logger().info('I heard: "%s"' % msg.data)

def main(args=None):
    rclpy.init(args=args)
    unity_ros_node = UnityRosNode()
    rclpy.spin(unity_ros_node)
    unity_ros_node.destroy_node()
    rclpy.shutdown()

if __name__ == '__main__':
    main()
