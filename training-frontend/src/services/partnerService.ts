import api from "../lib/apiClient";

export interface PartnerLogo {
 id: number;
 name: string;
 logoUrl: string;
 status: boolean;
 description: string;
}

export const getActivePartnerLogos = async (): Promise<PartnerLogo[]> => {
 const response = await api.get<PartnerLogo[]>("/partners/logos?status=true");
 return response.data;
};