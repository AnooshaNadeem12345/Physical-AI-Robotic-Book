import React from 'react';

function GlossaryTerm({ term, urdu, children }) {
  return (
    <div className="glossary-term">
      <strong>{term}</strong> {urdu && <em>({urdu})</em>}: {children}
    </div>
  );
}

export default GlossaryTerm;
