import React, { useEffect } from "react";
import { useDispatch, useSelector } from "react-redux";
import { fetchPartnerLogos } from "../../store/partnerSlice";
import { RootState, AppDispatch } from "../../store";
import ImageCard from "../Wrappers/ImageCard";
import "./ImageGridContainer.css";

import titulo from "../../assets/Titulo.png";
import iniciativasIA from "../../assets/IniciativasIA.png";
import osAgilistas from "../../assets/OsAgilistas.png";
import round from "../../assets/Round.png";
import dti from "../../assets/Dti.png";
import itemADefinir from "../../assets/ItemADefinir.png";

const fallbackImages: Record<string, string> = {
 "título": titulo,
 "iniciativas ia": iniciativasIA,
 "os agilistas": osAgilistas,
 "round": round,
 "item a definir": itemADefinir,
 "dti": dti
};

const ImageGridContainer: React.FC = () => {
 const dispatch = useDispatch<AppDispatch>();
 const { logos, loading, error } = useSelector(
(state: RootState) => state.partners
);

 useEffect(() => {
   dispatch(fetchPartnerLogos());
 }, [dispatch]);

 if (loading) return <p>Carregando...</p>;
 if (error) return <p style={{ color: "red" }}>{error}</p>;

 return (
   <div className="image-grid-container">
     {logos.map((logo) => {
       const normalizedName = logo.name.trim().toLowerCase();
       const imageSrc =
         fallbackImages[normalizedName] ||
         logo.logoUrl ||
         "https://via.placeholder.com/150?text=Sem+Imagem";

       return (
         <ImageCard
           key={logo.id}
           imageSrc={imageSrc}
           title={logo.name}
           description={logo.description}
           publishedDate={new Date().toLocaleDateString()}
         />
       );
     })}
   </div>
 );
};

export default ImageGridContainer;
