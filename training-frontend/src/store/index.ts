import { configureStore } from "@reduxjs/toolkit";
import partnerReducer from "./partnerSlice";

export const store = configureStore({
reducer: {
  partners: partnerReducer,
},
});

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;