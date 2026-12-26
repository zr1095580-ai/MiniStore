import { Component,inject } from '@angular/core';import { RouterLink } from '@angular/router';import { DecimalPipe } from '@angular/common';import { CartService } from '../services/cart.service';
@Component({selector:"app-cart",standalone:true,imports:[RouterLink,DecimalPipe],templateUrl:"./cart.html"})
export class Cart {cart=inject(CartService);}
