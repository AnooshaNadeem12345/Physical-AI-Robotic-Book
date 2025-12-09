# Tasks: Create Digital Twin Chapters (Module 2)

**Input**: Design documents from `specs/004-create-digital-twin-chapters/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Initialize the ROS 2 package structure for all code examples in Module 2.

- [ ] T001 Create the ROS 2 package directory `src-examples/module-2/digital_twin_examples`
- [ ] T002 Create the package manifest `src-examples/module-2/package.xml`
- [ ] T003 Create the Python package setup file `src-examples/module-2/setup.py`
- [ ] T004 Create the resource directory `src-examples/module-2/resource/` for Gazebo/Unity assets
- [ ] T005 Add an empty `__init__.py` to `src-examples/module-2/digital_twin_examples/__init__.py`

---

## Phase 2: Foundational (Blocking Prerequisites - Reused Components)

**Purpose**: Ensure the availability of shared Docusaurus components (from Module 1) for content creation.

**⚠️ CRITICAL**: Chapter writing cannot effectively begin without these components.

- [ ] T006 Verify that `<LabStep>`, `<AdvancedConcept>`, and `<GlossaryTerm>` React components are available in `src/components/` and configured in Docusaurus.

**Checkpoint**: Foundation ready - chapter implementation can now begin.

---

## Phase 3: User Story 1 - Physics Simulation in Gazebo (Chapter 4)

**Goal**: Create Chapter 4 covering Gazebo physics simulation.

**Independent Test**: The MDX file for Chapter 4 renders correctly. The code and assets for the Gazebo physics lab can be copied and run successfully on a ROS 2 Humble + Gazebo system, demonstrating the physics simulation.

### Implementation for User Story 1

- [ ] T007 [P] [US1] Create the chapter file `docs/module-2/ch-4-physics-simulation-gazebo.mdx`
- [ ] T008 [P] [US1] Create a sample robot URDF/SDF model `src-examples/module-2/resource/gazebo_robot.urdf.xacro`
- [ ] T009 [P] [US1] Create a simple Gazebo world file `src-examples/module-2/resource/empty.world`
- [ ] T010 [P] [US1] Implement a ROS 2 launch file for Gazebo simulation in `src-examples/module-2/launch/start_gazebo.launch.py`
- [ ] T011 [US1] Draft theoretical content on Gazebo physics, collision, and inertial properties in `docs/module-2/ch-4-physics-simulation-gazebo.mdx`
- [ ] T012 [US1] Write the Hands-on Lab section, guiding students to set up and run a physics simulation, embedding code/assets from `src-examples/module-2/` using `<LabStep>` in `docs/module-2/ch-4-physics-simulation-gazebo.mdx`
- [ ] T013 [US1] Write the Agent Skill Tutorial on Gazebo model generation in `docs/module-2/ch-4-physics-simulation-gazebo.mdx`
- [ ] T014 [US1] Write the Glossary section for Chapter 4 using `<GlossaryTerm>` in `docs/module-2/ch-4-physics-simulation-gazebo.mdx`

**Checkpoint**: Chapter 4 is complete and independently reviewable.

---

## Phase 4: User Story 2 - High-Fidelity Rendering & Sensor Simulation (Chapter 5)

**Goal**: Create Chapter 5 covering Unity high-fidelity rendering and sensor simulation.

**Independent Test**: The MDX file for Chapter 5 renders correctly. The Unity project can be opened, and the HRI scenario and sensor simulations can be run, with ROS 2 integration working correctly.

### Implementation for User Story 2

- [ ] T015 [P] [US2] Create the chapter file `docs/module-2/ch-5-rendering-sensor-simulation-unity.mdx`
- [ ] T016 [P] [US2] Prepare a basic Unity project template for robotics in `src-examples/module-2/unity_project/`
- [ ] T017 [P] [US2] Implement ROS TCP Connector setup and communication script in `src-examples/module-2/unity_project/Assets/Scripts/ROSTCPConnector.cs`
- [ ] T018 [P] [US2] Create example ROS 2 Python node for Unity communication in `src-examples/module-2/digital_twin_examples/unity_ros_node.py`
- [ ] T019 [P] [US2] Implement Unity sensor simulation examples (LiDAR, Depth, IMU) within `src-examples/module-2/unity_project/Assets/Scripts/SensorSims.cs`
- [ ] T020 [US2] Draft theoretical content on Unity rendering, HDRP, and sensor types in `docs/module-2/ch-5-rendering-sensor-simulation-unity.mdx`
- [ ] T021 [US2] Write the HRI scenario lab content using `<LabStep>` in `docs/module-2/ch-5-rendering-sensor-simulation-unity.mdx`
- [ ] T022 [US2] Write the Sensor Simulation labs content using `<LabStep>` in `docs/module-2/ch-5-rendering-sensor-simulation-unity.mdx`
- [ ] T023 [US2] Write the Agent Skill Tutorial on Unity asset integration in `docs/module-2/ch-5-rendering-sensor-simulation-unity.mdx`
- [ ] T024 [US2] Write the Glossary section for Chapter 5 using `<GlossaryTerm>` in `docs/module-2/ch-5-rendering-sensor-simulation-unity.mdx`

**Checkpoint**: Chapter 5 is complete and independently reviewable.

---

## Phase 5: Polish & Cross-Cutting Concerns

**Purpose**: Final validation and quality checks across all chapters in Module 2.

- [ ] T025 [P] Review and edit all written content for clarity, grammar, and style in `docs/module-2/*.mdx`
- [ ] T026 Validate all Gazebo simulation examples for reproducibility on ROS 2 Humble + Ubuntu 22.04 from `src-examples/module-2/`
- [ ] T027 Validate all Unity simulation examples for reproducibility on target platform from `src-examples/module-2/`
- [ ] T028 Validate that all MDX files render correctly without errors in a local Docusaurus build from `docs/module-2/`
- [ ] T029 Validate that all content adheres to RAG ingestion best practices and personalized hooks are present in `docs/module-2/*.mdx`

---

## Dependencies & Execution Order

### Phase Dependencies
- **Setup (Phase 1)**: Must be completed first.
- **Foundational (Phase 2)**: Depends on Setup. Blocks all chapter work.
- **User Stories (Phases 3-4)**: Depend on Foundational. Can be worked on in parallel by different teams/individuals.
- **Polish (Phase 5)**: Depends on all User Story phases being complete.

### User Story Dependencies
- All user stories (chapters) are independent and can be developed in parallel after Phase 2 is complete.

## Implementation Strategy

### Incremental Delivery
1.  Complete Setup + Foundational.
2.  Complete User Story 1 (Chapter 4) → Demo/Review.
3.  Complete User Story 2 (Chapter 5) → Demo/Review.
4.  Complete Polish phase.
Each chapter can be reviewed as a complete, independent unit of work.

### Parallel Team Strategy
With multiple developers:
1. Team completes Setup + Foundational together.
2. Once Foundational is done:
   - Developer A: User Story 1 (Chapter 4 - Gazebo)
   - Developer B: User Story 2 (Chapter 5 - Unity)
3. Stories complete and integrate independently.
