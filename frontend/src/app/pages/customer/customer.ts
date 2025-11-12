import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { CustomerDetailDialog } from '../customer-detail-dialog/customer-detail-dialog';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-customer',
  imports: [CommonModule],
  templateUrl: './customer.html',
  styleUrls: ['./customer.css'],
})
export class Customer {
  private modalService = inject(NgbModal);
  httpClient = inject(HttpClient);
  CustomerDetails: any;

  openModal() {
    this.modalService.open(CustomerDetailDialog).result.then((data) => {
      if (data.event === 'close') {
        this.GetCustomerDetails();
      }
    });
  }
  ngOnInit() {
    this.GetCustomerDetails();
  }
  GetCustomerDetails() {
    let apiUrl = 'https://localhost:44397/api/Customer';
    this.httpClient.get(apiUrl).subscribe((result) => {
      this.CustomerDetails = result;
      console.log(result);
    });
  }

  onEdit(customer: any) {
    const modalRef = this.modalService.open(CustomerDetailDialog);
    modalRef.componentInstance.customerData = customer;
    modalRef.result.then((data) => {
      if (data.event === 'close') {
        this.GetCustomerDetails();
       
      }
    });
  }
  OnDelete(customerId: any) {
    const isDelete = confirm('Are you sure to delete?');
    if (isDelete) {
      const apiUrl = `https://localhost:44397/api/Customer?CustomerId=${customerId}`;
      this.httpClient.delete(apiUrl).subscribe(() => {
        alert('Customer deleted successfully');
        this.GetCustomerDetails(); 
      });
    }
  }
}
