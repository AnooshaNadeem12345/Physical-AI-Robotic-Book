# Quickstart Guide for Authors

**Status**: Draft
**Date**: 2025-12-06

This guide provides a quick walkthrough for authors to create a new chapter that is compliant with the project's standards and structure.

## 1. File Creation

-   **Create the MDX File**: Create a new `.mdx` file in the appropriate module directory (e.g., `docs/module-1/ch-4-new-feature.mdx`).
-   **Import Components**: At the top of your file, import the necessary custom and built-in Docusaurus components:

    ```mdx
    import Tabs from '@theme/Tabs';
    import TabItem from '@theme/TabItem';
    import LabStep from '@site/src/components/LabStep';
    import AdvancedConcept from '@site/src/components/AdvancedConcept';
    import GlossaryTerm from '@site/src/components/GlossaryTerm';
    ```

## 2. Chapter Structure

Every chapter must follow this top-level structure.

```mdx
# Chapter Title

(Introduction to the chapter...)

## Section 1: First Concept

(Explanation of the first concept...)

<AdvancedConcept title="Deep Dive on Concept 1">
  (Optional: Deeper explanation...)
</AdvancedConcept>

## Section 2: Second Concept

(Explanation of the second concept...)

---

## Hands-on Lab: Chapter Objective

<LabStep number={1} title="First Step">
  (Instructions for step 1...)
</LabStep>

<LabStep number={2} title="Second Step">
  (Instructions for step 2...)
</LabStep>

---

## Agent Skill Tutorial: Skill Name

(Explanation and steps for the agent skill...)

---

## Glossary

<GlossaryTerm term="Term 1" urdu="ترجمہ">
  Definition for term 1.
</GlossaryTerm>

<GlossaryTerm term="Term 2" urdu="ترجمہ">
  Definition for term 2.
</GlossaryTerm>

... (10-15 terms total)

```

## 3. Authoring Guidelines

-   **Code Blocks**: Place all code examples inside standard Markdown code fences (e.g., ` ```python `).
-   **Use Tabs for Related Code**: When presenting multiple related files (like a publisher and subscriber), use the `<Tabs>` component as shown in the `mdx-components.md` contract.
-   **Lab Code Location**: Develop and test the source code for your labs within the `src-examples/` directory as a proper ROS 2 package. Copy the tested code into the code blocks in your `.mdx` file.
-   **Follow the Constitution**: Ensure all content adheres to the principles outlined in `.specify/memory/constitution.md`, especially regarding audience, style, and technical standards.

## 4. Validation

Before submitting your chapter, manually verify the following:
-   All code examples run correctly on a clean ROS 2 Humble + Ubuntu 22.04 environment.
-   The MDX file renders correctly without errors in a local Docusaurus development server.
-   All constitutional requirements (lab, glossary, agent skill tutorial) are present.
