# Data Model for Educational Content

**Status**: Draft
**Date**: 2025-12-06

This document defines the conceptual data model for the content in this project. This model is consistent across all modules.

## Core Entities

### 1. Chapter
The highest-level content entity. Each chapter is a self-contained learning module.
-   **Fields**:
    -   `title`: (string) The main title of the chapter.
    -   `module`: (integer) The module number it belongs to.
-   **Contains**:
    -   One or more `Section` entities.
    -   Exactly one `Lab` entity.
    -   Exactly one `AgentSkillTutorial` entity.
    -   Exactly one `Glossary` entity.

### 2. Section
A thematic subdivision of a Chapter that explains a core concept.
-   **Fields**:
    -   `title`: (string) The heading of the section.
    -   `content`: (MDX) The main explanatory text.
-   **Contains**:
    -   `CodeExample` entities and `AdvancedConcept` blocks.

### 3. Lab
A hands-on practical exercise for the chapter.
-   **Fields**:
    -   `title`: (string) The title of the lab.
    -   `objective`: (string) A short description of what the student will achieve.
-   **Contains**:
    -   One or more `LabStep` entities.

### 4. LabStep
A single, sequential step within a Lab.
-   **Fields**:
    -   `number`: (integer) The step number.
    -   `title`: (string) The title of the step.
-   **Contains**:
    -   `CodeExample` entities.

### 5. AgentSkillTutorial
A dedicated section that teaches how to build a specific AI agent skill.
-   **Contains**:
    -   A series of instructional steps and `CodeExample` entities.

### 6. Glossary
A collection of 10-15 key term definitions for a chapter.
-   **Contains**:
    -   Multiple `GlossaryTerm` entities.

### 7. GlossaryTerm
A single definition within a Glossary, designed to be "Urdu-ready".
-   **Fields**:
    -   `term`: (string) The word or phrase being defined.
    -   `definition`: (string) The explanation of the term.
    -   `urdu_translation`: (string) The Urdu translation of the term.

### 8. CodeExample
A block of code presented to the user.
-   **Fields**:
    -   `language`: (string) The programming language (e.g., `python`, `xml`, `bash`).
    -   `code`: (string) The raw code content.

### 9. AdvancedConcept
A special section for a deeper dive, used as a "personalized hook".
-   **Fields**:
    -   `title`: (string) The title of the advanced concept.
    -   `content`: (MDX) The detailed explanation.
