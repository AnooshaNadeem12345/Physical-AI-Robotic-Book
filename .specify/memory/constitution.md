<!--
---
Sync Impact Report
---
- **Version Change**: 0.0.0 → 1.0.0 (Initial ratification)
- **Summary**: Establishes the foundational principles for the "Physical AI & Humanoid Robotics" project, derived from the initial user request. This constitution defines the development workflow, content structure, technical standards, and system architecture.
- **Added Sections**:
  - Principle I: Structured Development Workflow
  - Principle II: Modular Content Architecture
  - Principle III: Comprehensive Chapter Requirements
  - Principle IV: Standardized Output Format
  - Principle V: Strict Technical Standards
  - Principle VI: System Architecture & Constraints
  - Principle VII: Style and Audience
- **Removed Sections**:
  - Generic template placeholders.
- **Templates Checked for Consistency**:
  - ✅ `.specify/templates/plan-template.md` (No update needed, generic)
  - ✅ `.specify/templates/spec-template.md` (No update needed, generic)
  - ✅ `.specify/templates/tasks-template.md` (No update needed, generic)
  - ✅ `.claude/commands/sp.constitution.md` (No update needed)
- **Follow-up TODOs**:
  - None
-->
# Physical AI & Humanoid Robotics Constitution

## Core Principles

### I. Structured Development Workflow
All development and content creation must adhere to the following sequence, ensuring a rigorous and predictable process:
1.  **Specification (Spec):** Define the requirements and scope.
2.  **Tasks:** Break down the specification into discrete, actionable tasks.
3.  **Plan:** Create a detailed execution plan for the implementation.
4.  **Implementation:** Execute the plan to produce the final output.

### II. Modular Content Architecture
The project's content is organized into a strict hierarchy of 4 modules and 12 chapters. The modules are thematically focused on ROS2, Gazebo/Unity, Isaac/Nav, and VLA.

### III. Comprehensive Chapter Requirements
Each of the 12 chapters is required to be a complete learning unit and MUST include the following four elements:
- A hands-on lab for practical experience.
- An Agent Skill tutorial.
- One advanced concept block for deep dives.
- An Urdu-ready glossary containing 10–15 key terms.

### IV. Standardized Output Format
All chapter content must be produced as Docusaurus-compatible MDX files. Files must be placed in the correct directory structure: `/docs/module-x/ch-y-title.md`. All diagrams and visual aids should be implemented as placeholders within the MDX files.

### V. Strict Technical Standards
The project adheres to a precise set of modern robotics and software standards.
- **Code:** All code must be written in Python 3 and use the `rclpy` library for ROS2 interactions.
- **Robotics Platforms:** Implementations must use ROS2 Humble, Isaac, Nav2, and VLA standards accurately.

### VI. System Architecture & Constraints
The integrated system has defined components and non-negotiable operational constraints.
- **Frontend:** Docusaurus v3.
- **RAG Backend:** A stack composed of FastAPI, Neon, and Qdrant.
- **Agent Skills:** Must be runnable within a Claude Code environment.
- **Authentication:** Personalization is handled via Better-Auth.com.
- **Build Integrity:** The project must have zero build errors.
- **RAG Fidelity:** The RAG (Retrieval-Augmented Generation) system must ONLY provide answers sourced directly from the book's content.
- **Translation Scope:** The translation toggle feature will only affect the glossary and specifically marked sections.

### VII. Style and Audience
Content must be authored with a clear, technical, and reproducible style. The target audience is Computer Science and AI students, and the tone should reflect this.

## Governance
This Constitution is the single source of truth for project rules and supersedes all other practices. All contributions, reviews, and automated processes must enforce these principles. Amendments require a documented proposal, review, and an explicit version bump.

**Version**: 1.0.0 | **Ratified**: 2025-12-06 | **Last Amended**: 2025-12-06