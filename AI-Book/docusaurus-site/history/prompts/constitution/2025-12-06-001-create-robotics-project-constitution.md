---
id: 20251206-001
title: Create Robotics Project Constitution
stage: constitution
date: 2025-12-06
surface: agent
model: gemini-pro
feature: none
branch: main
user: Admin
command: /sp.constitution
labels: [constitution, robotics, setup]
links:
  spec: null
  ticket: null
  adr: null
  pr: null
files:
 - .specify/memory/constitution.md
tests:
 - none
---

## Prompt

/sp.constitution

Project: Physical AI & Humanoid Robotics — Docusaurus book + RAG chatbot + Agent Skills.

Rules:
- Follow strict structure: Spec → Tasks → Plan → Implementation.
- 12 chapters, 4 modules (ROS2, Gazebo/Unity, Isaac/Nav, VLA).
- Each chapter must include:  
  • Hands-on lab  
  • Agent Skill tutorial  
  • 1 advanced concept block  
  • Urdu-ready glossary (10–15 terms)

Content:
- Output each chapter as MDX in /docs/module-x/ch-y-title.md
- Use accurate robotics standards (ROS2 Humble, Isaac, Nav2, VLA)
- Diagrams in MDX placeholders.
- Code: Python3, ROS2 (rclpy).

System:
- Docusaurus v3 compatible (sidebars + MDX).
- RAG backend: FastAPI + Neon + Qdrant.
- Agent Skills runnable in Claude Code.
- Personalization via Better-Auth.com.

Constraints:
- Zero build errors.
- RAG answers strictly from book content.
- Translation toggle only affects glossary + marked sections.

Style:
- Clear, technical, reproducible.
- For CS/AI students.

Expectation:
- All outputs auto-follow this constitution.

## Response snapshot

Created a new project constitution at `.specify/memory/constitution.md` based on the provided project rules. The constitution was set to version 1.0.0 and defines 7 core principles for the project, covering workflow, content structure, technical standards, and system architecture. Also created a Prompt History Record for the action.

## Outcome

- ✅ Impact: Successfully created and ratified the project constitution, establishing governance for all future work.
- 🧪 Tests: No tests were run. This was a documentation and process setup task.
- 📁 Files: Created `.specify/memory/constitution.md` and `history/prompts/constitution/2025-12-06-001-create-robotics-project-constitution.md`.
- 🔁 Next prompts: The user can now proceed with feature development (e.g., using `/sp.specify`) which will adhere to the new constitution.
- 🧠 Reflection: The process of deriving principles from a detailed prompt and embedding them into a formal document is a core strength. The automated PHR creation ensures traceability.

## Evaluation notes (flywheel)

- Failure modes observed: none
- Graders run and results (PASS/FAIL): PASS
- Prompt variant (if applicable): null
- Next experiment (smallest change to try): n/a
