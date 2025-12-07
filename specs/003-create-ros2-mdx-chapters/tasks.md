# Tasks: Create ROS 2 MDX Chapters

**Input**: Design documents from `specs/003-create-ros2-mdx-chapters/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/mdx-components.md

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Initialize the ROS 2 package structure for all code examples.

- [ ] T001 Create the ROS 2 package directory `src-examples/module-1/ros2_book_examples`
- [ ] T002 Create the package manifest `src-examples/module-1/package.xml`
- [ ] T003 Create the Python package setup file `src-examples/module-1/setup.py`
- [ ] T004 Create the resource directory `src-examples/module-1/resource/` for URDF files
- [ ] T005 Add an empty `__init__.py` to `src-examples/module-1/ros2_book_examples/__init__.py`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Create shared Docusaurus components required by all chapters.

**⚠️ CRITICAL**: No chapter writing can begin until this phase is complete.

- [ ] T006 [P] Create the `<LabStep>` React component in `src/components/LabStep.js`
- [ ] T007 [P] Create the `<AdvancedConcept>` React component in `src/components/AdvancedConcept.js`
- [ ] T008 [P] Create the `<GlossaryTerm>` React component in `src/components/GlossaryTerm.js`

**Checkpoint**: Foundation ready - chapter implementation can now begin.

---

## Phase 3: User Story 1 - Learning ROS 2 Basics (Chapter 1)

**Goal**: Create a chapter that teaches students the fundamentals of ROS 2 (Nodes, Topics, Services).

**Independent Test**: The MDX file for Chapter 1 renders correctly. The code for the publisher/subscriber lab can be copied and runs successfully on a ROS 2 Humble system, demonstrating communication between the two nodes.

### Implementation for User Story 1

- [ ] T009 [P] [US1] Create the chapter file `docs/module-1/ch-1-ros2-basics.mdx`
- [ ] T010 [P] [US1] Implement the publisher node example in `src-examples/module-1/ros2_book_examples/basic_publisher.py`
- [ ] T011 [P] [US1] Implement the subscriber node example in `src-examples/module-1/ros2_book_examples/basic_subscriber.py`
- [ ] T012 [US1] Draft the theoretical content on ROS 2 Nodes, Topics, and Services in `docs/module-1/ch-1-ros2-basics.mdx`
- [ ] T013 [US1] Write the Hands-on Lab section, embedding code from `basic_publisher.py` and `basic_subscriber.py` using `<LabStep>` components in `docs/module-1/ch-1-ros2-basics.mdx`
- [ ] T014 [US1] Write the Agent Skill Tutorial on how to introspect a ROS 2 graph in `docs/module-1/ch-1-ros2-basics.mdx`
- [ ] T015 [US1] Write the Glossary section with 10-15 terms using the `<GlossaryTerm>` component in `docs/module-1/ch-1-ros2-basics.mdx`

**Checkpoint**: Chapter 1 is complete and independently reviewable.

---

## Phase 4: User Story 2 - Controlling ROS 2 with Python (Chapter 2)

**Goal**: Create a chapter that teaches students how to use the `rclpy` library for Python-based ROS 2 control.

**Independent Test**: The MDX file for Chapter 2 renders correctly. The lab code runs successfully, demonstrating the use of `rclpy` features like timers or parameters.

### Implementation for User Story 2

- [ ] T016 [P] [US2] Create the chapter file `docs/module-1/ch-2-python-ros-control.mdx`
- [ ] T017 [P] [US2] Implement the `rclpy` lab example (e.g., a node with a timer) in `src-examples/module-1/ros2_book_examples/timed_node.py`
- [ ] T018 [US2] Draft the theoretical content on `rclpy` concepts in `docs/module-1/ch-2-python-ros-control.mdx`
- [ ] T019 [US2] Write the Hands-on Lab section, embedding code from `timed_node.py` using `<LabStep>` components in `docs/module-1/ch-2-python-ros-control.mdx`
- [ ] T020 [US2] Write the Agent Skill Tutorial on generating node boilerplate in `docs/module-1/ch-2-python-ros-control.mdx`
- [ ] T021 [US2] Write the Glossary section for `rclpy` terms in `docs/module-1/ch-2-python-ros-control.mdx`

**Checkpoint**: Chapter 2 is complete and independently reviewable.

---

## Phase 5: User Story 3 - Modeling a Humanoid Robot (Chapter 3)

**Goal**: Create a chapter that teaches students the basics of robot modeling with URDF and Xacro.

**Independent Test**: The MDX file for Chapter 3 renders correctly. The URDF and Xacro files can be successfully visualized in RViz.

### Implementation for User Story 3

- [ ] T022 [P] [US3] Create the chapter file `docs/module-1/ch-3-humanoid-modeling-urdf.mdx`
- [ ] T023 [P] [US3] Implement the simple robot arm URDF example in `src-examples/module-1/resource/simple_arm.urdf.xacro`
- [ ] T024 [US3] Draft the theoretical content on URDF and Xacro concepts in `docs/module-1/ch-3-humanoid-modeling-urdf.mdx`
- [ ] T025 [US3] Write the Hands-on Lab section, guiding the creation of `simple_arm.urdf.xacro` using `<LabStep>` components in `docs/module-1/ch-3-humanoid-modeling-urdf.mdx`
- [ ] T026 [US3] Write the Agent Skill Tutorial on generating a basic URDF link in `docs/module-1/ch-3-humanoid-modeling-urdf.mdx`
- [ ] T027 [US3] Write the Glossary section for URDF terms in `docs/module-1/ch-3-humanoid-modeling-urdf.mdx`

**Checkpoint**: Chapter 3 is complete and independently reviewable.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Final validation and quality checks across all chapters.

- [ ] T028 [P] Review and edit all written content for clarity, grammar, and style in `docs/module-1/*.mdx`
- [ ] T029 Validate all code examples for reproducibility on a clean ROS 2 Humble + Ubuntu 22.04 environment from `src-examples/module-1/`
- [ ] T030 Validate that all MDX files render correctly without errors in a local Docusaurus build from `docs/module-1/`

---

## Dependencies & Execution Order

### Phase Dependencies
- **Setup (Phase 1)**: Must be completed first.
- **Foundational (Phase 2)**: Depends on Setup. Blocks all chapter work.
- **User Stories (Phases 3-5)**: Depend on Foundational. Can be worked on in parallel after Phase 2 is complete.
- **Polish (Phase 6)**: Depends on all User Story phases being complete.

### User Story Dependencies
- All user stories (chapters) are independent and can be developed in parallel by different authors after Phase 2 is complete.

## Implementation Strategy

### Incremental Delivery
1.  Complete Setup + Foundational.
2.  Complete User Story 1 (Chapter 1) → Demo/Review.
3.  Complete User Story 2 (Chapter 2) → Demo/Review.
4.  Complete User Story 3 (Chapter 3) → Demo/Review.
5.  Complete Polish phase.
Each chapter can be reviewed as a complete, independent unit of work.
