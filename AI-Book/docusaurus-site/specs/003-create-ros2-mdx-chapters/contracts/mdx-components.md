# MDX Component Contracts

**Status**: Draft
**Date**: 2025-12-06

This document defines the contract and usage for custom React components to be used within MDX files for this project. This ensures consistency and a high-quality user experience.

## 1. `<LabStep>` Component

Used to structure all hands-on labs into clear, numbered steps.

-   **Props**:
    -   `number: int` (required): The sequential step number.
    -   `title: string` (required): The title of the step, which will be displayed in an `<h2>` or `<h3>` tag.
-   **Content**: The body of the component can contain any valid MDX, including explanatory text, code blocks, and images.
-   **Example Usage**:
    ```mdx
    import LabStep from '@site/src/components/LabStep';

    <LabStep number={1} title="Create a ROS 2 Package">
      First, we need to create a package to hold our nodes. Run the following
      command in your terminal:
      ```bash
      ros2 pkg create --build-type ament_python my_first_package
      ```
    </LabStep>
    ```

## 2. `<AdvancedConcept>` Component

Used as a callout or "aside" to provide deeper dives into a topic without disrupting the main flow of the text.

-   **Props**:
    -   `title: string` (required): The title of the advanced concept.
-   **Content**: The main body of the callout, which can be any valid MDX. The component will render this content within a styled `<div>` or `<aside>` block.
-   **Example Usage**:
    ```mdx
    import AdvancedConcept from '@site/src/components/AdvancedConcept';

    <AdvancedConcept title="Quality of Service (QoS) In-Depth">
      While our publisher uses default settings, ROS 2 provides a rich set of
      Quality of Service policies that allow you to control reliability,
      durability, and more...
    </AdvancedConcept>
    ```

## 3. `<GlossaryTerm>` Component

Used to define a single term within a chapter's glossary section. Ensures all glossaries have a consistent format and supports the "Urdu-ready" requirement.

-   **Props**:
    -   `term: string` (required): The term being defined.
    -   `urdu: string` (required): The Urdu translation of the term.
-   **Content**: The definition of the term.
-   **Example Usage**:
    ```mdx
    import GlossaryTerm from '@site/src/components/GlossaryTerm';

    <GlossaryTerm term="Node" urdu="نوڈ">
      A fundamental ROS 2 concept. A node is an executable that uses ROS 2 to
      communicate with other nodes.
    </GlossaryTerm>
    ```

## 4. Docusaurus `<Tabs>` Component (Built-in)

This standard Docusaurus component will be used to group related code blocks or content, such as showing a publisher and subscriber side-by-side.

-   **Example Usage**:
    ```mdx
    import Tabs from '@theme/Tabs';
    import TabItem from '@theme/TabItem';

    <Tabs>
      <TabItem value="pub" label="publisher_node.py" default>
        ```python
        # Code for the publisher
        ```
      </TabItem>
      <TabItem value="sub" label="subscriber_node.py">
        ```python
        # Code for the subscriber
        ```
      </TabItem>
    </Tabs>
    ```
