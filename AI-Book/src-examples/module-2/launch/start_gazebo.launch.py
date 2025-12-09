import os
from ament_index_python.packages import get_package_share_directory
from launch import LaunchDescription
from launch.actions import DeclareLaunchArgument
from launch.substitutions import LaunchConfiguration, Command
from launch_ros.actions import Node
from launch.conditions import IfCondition

def generate_launch_description():
    # Get the package directory
    digital_twin_examples_dir = get_package_share_directory('digital_twin_examples')
    
    # Declare launch arguments
    use_sim_time = LaunchConfiguration('use_sim_time', default='true')
    world_file_name = LaunchConfiguration('world_file', default=os.path.join(
        digital_twin_examples_dir, 'resource', 'empty.world'))
    urdf_file_name = LaunchConfiguration('urdf_file', default=os.path.join(
        digital_twin_examples_dir, 'resource', 'gazebo_robot.urdf.xacro'))

    # Process the URDF file with xacro
    robot_description = Command(['xacro ', urdf_file_name])

    # Start Gazebo server
    start_gazebo_server_cmd = Node(
        package='gazebo_ros',
        executable='gazebo_node.py',
        arguments=[world_file_name, '-s', 'libgazebo_ros_factory.so'],
        output='screen'
    )

    # Robot State Publisher
    robot_state_publisher_node = Node(
        package='robot_state_publisher',
        executable='robot_state_publisher',
        name='robot_state_publisher',
        output='screen',
        parameters=[{'use_sim_time': use_sim_time, 'robot_description': robot_description}],
    )

    # Spawn robot in Gazebo
    spawn_entity_cmd = Node(
        package='gazebo_ros',
        executable='spawn_entity.py',
        arguments=['-topic', 'robot_description', '-entity', 'simple_robot'],
        output='screen'
    )

    return LaunchDescription([
        DeclareLaunchArgument(
            'use_sim_time',
            default_value='true',
            description='Use simulation (Gazebo) clock if true'),
        DeclareLaunchArgument(
            'world_file',
            default_value=os.path.join(digital_twin_examples_dir, 'resource', 'empty.world'),
            description='Full path to the world file to load'),
        DeclareLaunchArgument(
            'urdf_file',
            default_value=os.path.join(digital_twin_examples_dir, 'resource', 'gazebo_robot.urdf.xacro'),
            description='Full path to the URDF file to load'),

        start_gazebo_server_cmd,
        robot_state_publisher_node,
        spawn_entity_cmd,
    ])
