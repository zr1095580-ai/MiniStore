import { Component,input,output,inject } from '@angular/core';import { RouterLink } from '@angular/router';import { DecimalPipe } from '@angular/common';import { Product } from '../../models/product';import { CartService } from '../../services/cart.service';
@Component({selector:"app-product-card",standalone:true,imports:[RouterLink,DecimalPipe],templateUrl:"./product-card.html"})
export class ProductCard {product=input.required<Product>();deleted=output<number>();cart=inject(CartService);}
