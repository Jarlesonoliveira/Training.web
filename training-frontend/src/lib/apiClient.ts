import axios from "axios";

console.log("API URL carregada:", import.meta.env.VITE_API_URL);

const api = axios.create({
baseURL: import.meta.env.VITE_API_URL || "http://localhost:5000/api",
timeout: 10000,
});

export default api;
