import { Product } from './product';
export interface CartItem {product:Product;quantity:number;}
export interface OrderRequest {customerName:string;phone:string;address:string;items:{productId:number;quantity:number}[];}
export interface OrderResponse {id:number;totalAmount:number;orderDate:string;}
