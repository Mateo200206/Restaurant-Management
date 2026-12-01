import { Component, inject, OnInit, signal, input } from '@angular/core';
import { ProductFormModel, ProductRequest } from '../../interfaces/product';
import { CategoriesService } from '../../services/categories-service';
import { ProductsService } from '../../services/products-service';
import { Router, RouterLink } from '@angular/router';
import { form, required, maxLength, min, max, FormField } from '@angular/forms/signals';
import { Spinner } from '../../components/spinner/spinner';

@Component({
  selector: 'app-product-form',
  imports: [FormField, RouterLink, Spinner],
  templateUrl: './product-form.html',
  styleUrl: './product-form.scss',
})
export class ProductForm implements OnInit {
  router = inject(Router)
  categoriesService = inject(CategoriesService)
  productsService = inject(ProductsService);
  id = input<number>();
  loading = signal(true);
  sending = signal(false);

  async ngOnInit(){
    try{
      await this.categoriesService.getMyCategories();
      const id = this.id();
      if (id) {
        const product = await this.productsService.getProductById(id);
        if (product) {
          this.productModel.set({
            name: product.name,
            description: product.description ?? "",
            price: product.price,
            imageUrl: product.imageUrl ?? "",
            isFeatured: product.isFeatured,
            categoryId: String(product.categoryId)
          });
          this.discountModel.set({ discountPercentage: product.discountPercentage });
        }
      }
    }finally{
      this.loading.set(false);
    }
  }

  productModel = signal<ProductFormModel>({
    name: "",
    description: "",
    price: 0,
    imageUrl: "",
    isFeatured: false,
    categoryId: "",
  });
  productForm = form(this.productModel, (schema) => {
    required(schema.name);
    maxLength(schema.name, 50);
    min(schema.price, 0.01);
    max(schema.price, 100000);
    required(schema.categoryId);
  });

  async onSubmit(event: Event) {
    event.preventDefault();
    const data: ProductRequest = {
      name: this.productModel().name,
      description: this.productModel().description,
      price: this.productModel().price,
      imageUrl: this.productModel().imageUrl,
      isFeatured: this.productModel().isFeatured,                                 
      categoryId: Number(this.productModel().categoryId)
    };
    const id = this.id();
    this.sending.set(true);
    try{
      let res;
      if (id) {
        res = await this.productsService.updateProduct(id, data);
      } else {
        res = await this.productsService.createProduct(data);
      }

      if (res) {
        this.router.navigate(["/admin"]);
      }
    }finally{
      this.sending.set(false);
    }
  }

  discountModel = signal({ discountPercentage: 0 });
  discountForm = form(this.discountModel, (schema) => {
    min(schema.discountPercentage, 0);
    max(schema.discountPercentage, 100);
  });

  async onSubmitDiscount(event: Event) {
    event.preventDefault();
    const id = this.id();
    if (!id) return;
    this.sending.set(true);
    try{
      const ok = await this.productsService.setDiscount(id, this.discountModel().discountPercentage);
      if (ok) this.router.navigate(["/admin"]);
    }finally{
      this.sending.set(false);
    }
  }
    
}
