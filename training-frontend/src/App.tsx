import { ConfigProvider } from "antd";
import ImageGridContainer from "./components/GridContainer/ImageGridContainer";
import Header from "./components/Header/Header";
import "./styles/App.css";
import { customTheme } from "./styles/theme";

function App() {
	return (
		<ConfigProvider theme={customTheme}>
			<Header />
			<main style={{ padding: "16px" }}>
				<ImageGridContainer />
			</main>
		</ConfigProvider>
	);
}

export default App;
