import clsx from 'clsx';
import Link from '@docusaurus/Link';
import useDocusaurusContext from '@docusaurus/useDocusaurusContext';
import Layout from '@theme/Layout';
import HomepageFeatures from '@site/src/components/HomepageFeatures'; // Re-import HomepageFeatures

import Heading from '@theme/Heading';
import styles from './index.module.css';

function HomepageHeader() {
  return (
    <header className={clsx('hero hero--primary', styles.heroBanner)}>
      <div className="container">
        <Heading as="h1" className="hero__title">
          Physical AI & Humanoid Robotics
        </Heading>
        <p className="hero__subtitle">Bridging the gap between intent and action for intelligent humanoid robots.</p>
        <div className={styles.buttons}>
          <Link
            className="button button--secondary button--lg"
            to="/docs/intro">
            Explore Our Modules
          </Link>
        </div>
      </div>
    </header>
  );
}

// Removed ModulesSection component definition


export default function Home() {
  return (
    <Layout
      title="Physical AI & Humanoid Robotics"
      description="Bridging the gap between intent and action for intelligent humanoid robots.">
      <HomepageHeader />
      <main>
        <HomepageFeatures /> {/* Use HomepageFeatures here */}
      </main>
    </Layout>
  );
}
