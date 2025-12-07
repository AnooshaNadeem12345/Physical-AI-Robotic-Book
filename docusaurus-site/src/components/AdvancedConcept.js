import React from 'react';

function AdvancedConcept({ title, children }) {
  return (
    <div className="advanced-concept">
      <h4>Advanced Concept: {title}</h4>
      <div>{children}</div>
    </div>
  );
}

export default AdvancedConcept;
