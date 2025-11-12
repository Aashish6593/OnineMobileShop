import { Component, inject } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-inventory',
  imports: [FormsModule, CommonModule],
  templateUrl: './inventory.html',
  styleUrl: './inventory.css',
})
export class Inventory {
  isUpdate: boolean = false;
  httpClient = inject(HttpClient);
  inventoryDto: any;

  inventoryData = {
    productId: '',
    productName: '',
    stockAvailable: 0,
    reorderStock: 0,
  };
  ngOnInit(): void {
    this.inventoryDetails();
  }
  inventoryDetails() {
    let apiUrl = 'https://localhost:44397/api/inventory';
    this.httpClient.get(apiUrl).subscribe((data) => {
      this.inventoryDto = data;
      console.log(this.inventoryDto);
    });
    this.inventoryData = {
      productId: '',
      productName: '',
      stockAvailable: 0,
      reorderStock: 0,
    };
    this.isUpdate = false;
  }
  onEdit(inventory: any) {
    this.inventoryData.productId = inventory.ProductId;
    this.inventoryData.productName = inventory.ProductName;
    this.inventoryData.stockAvailable = inventory.StockAvailable;
    this.inventoryData.reorderStock = inventory.ReorderStock;
    this.isUpdate = true;
  }
  OnDelete(productId: any) {
    const isDelete = confirm('Are you sure to delete?');
    if (isDelete) {
      let apiUrl = `https://localhost:44397/api/Inventory?ProductId=${productId}`;
      this.httpClient.delete(apiUrl).subscribe((data) => {
        console.log(data);
        this.inventoryDetails();
      });
    }
  }
  onsubmit(): void {
    let apiUrl = 'https://localhost:44397/api/inventory';
    let httpOptions = {
      headers: new HttpHeaders({
        Authorization: 'Aashish-auth-token',
        'Content-Type': 'application/json',
      })
    };
    if (!this.isUpdate) {
      this.httpClient.post(apiUrl, this.inventoryData, httpOptions).subscribe({
        next: (v) => {
          console.log('Success', v), alert('Form Submitted ' + JSON.stringify(this.inventoryData));
          this.inventoryDetails();
        },
        error: (e) => console.log('Error', e),
      });
    } else {
      this.httpClient.put(apiUrl, this.inventoryData, httpOptions).subscribe({
        next: (v) => {
          console.log('Success', v), alert('Form Submitted ' + JSON.stringify(this.inventoryData));
          this.inventoryDetails();
        },
        error: (e) => console.log('Error', e),
      });
    }
  }
}
