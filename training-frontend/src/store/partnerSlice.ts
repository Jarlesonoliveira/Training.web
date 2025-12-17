import { createSlice, createAsyncThunk } from "@reduxjs/toolkit";
import { getActivePartnerLogos, PartnerLogo } from "../services/partnerService";

interface PartnerState {
 logos: PartnerLogo[];
 loading: boolean;
 error: string | null;
}

const initialState: PartnerState = {
 logos: [],
 loading: false,
 error: null,
};

// Thunk para buscar logos
export const fetchPartnerLogos = createAsyncThunk(
 "partners/fetchLogos",
 async (_, { rejectWithValue }) => {
   try {
     return await getActivePartnerLogos();
   } catch (error) {
     return rejectWithValue("Falha ao carregar logos");
   }
 }
);

const partnerSlice = createSlice({
 name: "partners",
 initialState,
 reducers: {},
 extraReducers: (builder) => {
   builder
     .addCase(fetchPartnerLogos.pending, (state) => {
       state.loading = true;
       state.error = null;
     })
     .addCase(fetchPartnerLogos.fulfilled, (state, action) => {
       state.loading = false;
       state.logos = action.payload;
     })
     .addCase(fetchPartnerLogos.rejected, (state, action) => {
       state.loading = false;
       state.error = action.payload as string;
     });
 },
});

export default partnerSlice.reducer;
