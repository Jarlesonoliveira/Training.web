declare type Nullable<T> = T | null;
declare type Optional<T> = T | undefined;

interface ApiResponse<T> {
data: T;
message?: string;
status: number;
}