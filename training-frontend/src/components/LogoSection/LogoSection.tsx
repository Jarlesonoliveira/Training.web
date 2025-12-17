import React from "react";
import "./LogoSection.css";

interface Logo {
id: number;
name: string;
logoUrl: string;
websiteUrl?: string;
}

interface LogoSectionProps {
logos: Logo[];
}

const LogoSection: React.FC<LogoSectionProps> = ({ logos }) => {
return (
  <section className="logo-section">
    <div className="logo-grid">
      {logos.map((logo) => (
        <a
          key={logo.id}
          href={logo.websiteUrl || "#"}
          target="_blank"
          rel="noopener noreferrer"
          className="logo-item"
        >
          <img
            src={logo.logoUrl}
            alt={logo.name}
            loading="lazy"
            className="logo-image"
          />
        </a>
      ))}
    </div>
  </section>
);
};

export default LogoSection;