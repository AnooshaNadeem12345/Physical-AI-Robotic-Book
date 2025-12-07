import clsx from 'clsx';
import Heading from '@theme/Heading';
import styles from './styles.module.css';

const FeatureList = [
  {
    title: 'Module 1: ROS 2 Fundamentals',
    Svg: require('@site/static/img/undraw_docusaurus_mountain.svg').default,
    description: (
      <>
        Dive into the core concepts of ROS 2, the essential communication and control framework for modern robotics. Learn how nodes, topics, and services enable robots to sense, process, and act in real-time.
      </>
    ),
  },
  {
    title: 'Module 2: Humanoid Robot Design & Basic Navigation',
    Svg: require('@site/static/img/undraw_docusaurus_tree.svg').default,
    description: (
      <>
        Explore the principles of humanoid robot physical modeling using URDF and how to implement basic navigation. Understand the integration of mechanics, electronics, and software for guiding robot movement.
      </>
    ),
  },
  {
    title: 'Module 3: Advanced Perception & Planning with NVIDIA Isaac',
    Svg: require('@site/static/img/undraw_docusaurus_react.svg').default,
    description: (
      <>
        Discover NVIDIA Isaac Sim for photorealistic simulation and synthetic data generation. Learn about Isaac ROS for VSLAM pipelines, and Nav2 for advanced bipedal path-planning, forming the core of an AI robot brain.
      </>
    ),
  },
  {
    title: 'Module 4: Human-Robot Interaction with Vision-Language-Action',
    Svg: require('@site/static/img/undraw_docusaurus_mountain.svg').default,
    description: (
      <>
        Explore how LLMs bridge the gap between human language and robot action. Learn about Voice-to-Action with OpenAI Whisper, LLM-driven Cognitive Planning, and integrated VLA systems for autonomous humanoids.
      </>
    ),
  },
];

function Feature({Svg, title, description}) {
  return (
    <div className={clsx('col col--4')}>
      <div className="text--center">
        <Svg className={styles.featureSvg} role="img" />
      </div>
      <div className="text--center padding-horiz--md">
        <Heading as="h3">{title}</Heading>
        <p>{description}</p>
      </div>
    </div>
  );
}

export default function HomepageFeatures() {
  return (
    <section className={styles.features}>
      <div className="container">
        <div className="row">
          {FeatureList.map((props, idx) => (
            <Feature key={idx} {...props} />
          ))}
        </div>
      </div>
    </section>
  );
}