import React from 'react';

function LabStep({ number, title, children }) {
  return (
    <div className="lab-step">
      <h3>Step {number}: {title}</h3>
      <div>{children}</div>
    </div>
  );
}

export default LabStep;
