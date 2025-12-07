# Data Model for Educational Content

**Status**: Draft
**Date**: 2025-12-06

This document defines the conceptual data model for the content in this project. These are not database tables but rather the structured entities that comprise the educational material.

## Core Entities

### 1. Chapter
The highest-level content entity. Each chapter is a self-contained learning module.
-   **Fields**:
    -   `title`: (string) The main title of the chapter (e.g., "ROS 2 Basics").
    -   `module`: (integer) The module number it belongs to.
    -   `slug`: (string) The URL-friendly identifier.
-   **Contains**:
    -   One or more `Section` entities.
    -   Exactly one `Lab` entity.
    -   Exactly one `AgentSkillTutorial` entity.
    -   Exactly one `Glossary` entity.

### 2. Section
A thematic subdivision of a Chapter that explains a core concept.
-   **Fields**:
    -   `title`: (string) The heading of the section (e.g., "Understanding ROS 2 Nodes").
    -   `content`: (MDX) The main explanatory text.
-   **Contains**:
    -   Zero or more `CodeExample` entities.
    -   Optionally, one `AdvancedConcept` block.

### 3. Lab
A hands-on practical exercise for the chapter.
-   **Fields**:
    -   `title`: (string) The title of the lab (e.g., "Building a Simple Publisher/Subscriber").
    -   `objective`: (string) A short description of what the student will achieve.
-   **Contains**:
    -   One or more `LabStep` entities.

### 4. LabStep
A single, sequential step within a Lab.
-   **Fields**:
    -   `number`: (integer) The step number.
    -   `title`: (string) The title of the step.
    -   `content`: (MDX) Instructions for the student.
-   **Contains**:
    -   One or more `CodeExample` entities.

### 5. AgentSkillTutorial
A dedicated section that teaches how to build a specific AI agent skill related to the chapter content.
-   **Fields**:
    -   `title`: (string) e.g., "Agent Skill: Describing a ROS 2 Graph".
    -   `goal`: (string) The specific skill the agent will acquire.
-   **Contains**:
    -   A series of instructional steps and `CodeExample` entities.

### 6. Glossary
A collection of key term definitions for a chapter.
-   **Fields**:
    -   `title`: (string) Always "Glossary".
-   **Contains**:
    -   10-15 `GlossaryTerm` entities.

### 7. GlossaryTerm
A single definition within a Glossary.
-   **Fields**:
    -   `term`: (string) The word or phrase being defined (e.g., "Node").
    -   `definition`: (string) The explanation of the term.
    -   `urdu_translation`: (string) The Urdu translation of the term.

### 8. CodeExample
A block of code presented to the user.
-   **Fields**:
    -   `language`: (string) The programming language (e.g., `python`, `xml`, `bash`).
    -   `code`: (string) The raw code content.
    -   `source_file`: (string, optional) A path to the file in the `src-examples/` directory from which the code is sourced.

### 9. AdvancedConcept
A special section for a deeper dive into a related topic.
-   **Fields**:
    -   `title`: (string) The title of the advanced concept.
    -   `content`: (MDX) The detailed explanation.
