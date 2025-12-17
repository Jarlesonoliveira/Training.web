import React from "react";
import "./ImageCard.css";

interface ImageCardProps {
imageSrc: string;
title: string;
description: string;
publishedDate?: string;
}

const ImageCard: React.FC<ImageCardProps> = ({ imageSrc, title, description, publishedDate }) => {
return (
  <div className="image-card">
    <img src={imageSrc} alt={title} className="image-card__img" />
    <div className="image-card__content">
      <h3 className="image-card__title">{title}</h3>
      <p className="image-card__desc">{description}</p>
      {publishedDate && (
        <p className="image-card__footer">Publicado em {publishedDate}</p>
      )}
    </div>
  </div>
);
};

export default ImageCard;
