# Research & Decisions for ROS 2 MDX Chapters

**Status**: Completed
**Date**: 2025-12-06

This document records the research and key technical decisions made during the planning phase for the "Create ROS 2 MDX Chapters" feature.

## 1. ROS 2 Version: Humble vs. Iron

- **Research**: An investigation into ROS 2 distributions revealed that Iron Irwini is non-viable as its end-of-life (EOL) was in December 2024. The two primary Long-Term Support (LTS) options are Humble Hawksbill (EOL May 2027) and the newer Jazzy Jalisco (EOL May 2029). While Jazzy is the most recent LTS release, this project has specific constraints.
- **Decision**: The project will exclusively use **ROS 2 Humble Hawksbill**.
- **Rationale**:
    - **Constitutional Mandate**: Principle V of the project constitution explicitly standardizes on ROS 2 Humble.
    - **Specification Requirement**: The feature specification requires that all code is tested and works on ROS 2 Humble.
    - **Stability**: As an LTS release, Humble is mature, stable, and has extensive community support, making it a reliable choice for educational content.
- **Alternatives Considered**:
    - **ROS 2 Jazzy**: Rejected because it violates the project's constitutional standards, despite being a newer LTS release.

## 2. `rclpy` Node Structure

- **Research**: Best practices for writing Python nodes in ROS 2 consistently recommend a modern, object-oriented approach. This improves code organization, reusability, and integration with ROS 2's features like logging and parameters.
- **Decision**: All Python nodes in the tutorials will be written as classes inheriting from `rclpy.node.Node`. A standard `main` function boilerplate will be used to initialize, run (`spin`), and cleanly shut down the node.
- **Rationale**:
    - **Maintainability**: The OOP structure encapsulates node logic, making it easier for students to understand and for instructors to maintain.
    - **ROS 2 Integration**: This pattern properly integrates with ROS 2 systems, such as using `self.get_logger()` for output and `self.create_timer()` for periodic tasks, which are better practices than using `print()` or `time.sleep()`.
    - **Clarity**: A consistent structure across all labs reduces cognitive load for students, allowing them to focus on the specific logic of each new concept.
- **Alternatives Considered**:
    - **Simple scripts**: Using top-level, procedural scripts was rejected as it is not a scalable or idiomatic ROS 2 practice and teaches poor habits.

## 3. URDF Modeling Depth

- **Research**: For beginners, URDF's complexity can be a significant hurdle. Best practices strongly advise starting with simple representations and progressively adding detail. A key distinction is made between visual and collision models.
- **Decision**: The URDF chapter will adopt a "simple first, progressive detail" approach.
    1.  **Core Concepts**: Labs will start by building models using only primitive shapes (`<box>`, `<cylinder>`, `<sphere>`) for both `<visual>` and `<collision>` elements.
    2.  **Collision Simplicity**: The importance of keeping collision geometry simple for performance will be a key teaching point.
    3.  **Xacro**: The `xacro` macro language will be introduced early as the standard way to write URDF to promote modularity and reusability.
    4.  **Advanced Visuals**: As an advanced topic, the tutorial will demonstrate how to swap a primitive `<visual>` element with a detailed 3D mesh file (e.g., `.stl`).
- **Rationale**: This layered approach prevents overwhelming beginners, builds a strong conceptual foundation, and introduces professional tools like `xacro` in a structured manner.
- **Alternatives Considered**:
    - **Starting with complex meshes**: Rejected as it would obscure the fundamental concepts of links and joints and require students to learn CAD-exporting workflows prematurely.

## 4. Hands-on Labs in Docusaurus (MDX)

- **Research**: Docusaurus is built with MDX, which allows embedding React components directly in Markdown. While a live code editor plugin exists, it is not suitable for ROS 2 development, which requires a full terminal and environment.
- **Decision**: Labs will be structured as a series of steps using custom MDX components. The workflow will be:
    1.  **Custom `<LabStep>` Component**: A React component will be created to format each step with a number, title, and descriptive text for a consistent user experience.
    2.  **Standard Code Blocks**: Code will be presented in standard, non-editable Docusaurus code blocks with a copy button.
    3.  **External Execution**: Instructions will clearly guide the user to copy the code and execute it in their local ROS 2 development environment (e.g., a new terminal).
    4.  **`Tabs` Component**: The built-in Docusaurus `Tabs` component will be used to group related code files (e.g., a publisher and a subscriber node) in a single, compact view.
- **Rationale**: This approach provides a clean, guided learning experience within Docusaurus while correctly acknowledging that ROS 2 development happens in a dedicated terminal environment, not a web browser. It focuses on the "hands-on" aspect of running real ROS 2 nodes.
- **Alternatives Considered**:
    - **Live Code Editor**: Rejected as it is technically infeasible for compiling and running ROS 2 nodes that require a complex underlying environment.
