import { Input } from "antd";
import React, { useState } from "react";
import logoDti from "../../assets/LogoDti.png";
import menuIcon from "../../assets/MenuIcon.png";
import pesquisaIcon from "../../assets/PesquisaIcon.png";
import "./Header.css";

const Header: React.FC = () => {
	const [menuOpen, setMenuOpen] = useState(false);

	return (
		<header className="app-header">
			<div className="header-inner">
				{/* Bloco esquerdo: menu icon + logo DTI */}
				<div className="header-left">
					<img
						src={menuIcon}
						alt="Menu icon"
						className="menu-icon"
						onClick={() => setMenuOpen(!menuOpen)}
					/>
					<div className="header-logo">
						<img src={logoDti} alt="Logo DTI" />
					</div>
				</div>

				{/* Campo de pesquisa responsivo */}
				<div className="header-search">
					<Input
						placeholder="Clique para pesquisar"
						suffix={
							<img
								src={pesquisaIcon}
								alt="Ícone de pesquisa"
								className="search-icon"
							/>
						}
						style={{
							width: "100%",
							height: "100%",
							borderRadius: 28,
							background: "var(--Schemes-Surface-Container-High, #ECE6F0)",
						}}
					/>
				</div>
			</div>
		</header>
	);
};

export default Header;
