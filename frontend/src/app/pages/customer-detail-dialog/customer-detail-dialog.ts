import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { inject } from '@angular/core';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';

@Component({
  selector: 'app-customer-detail-dialog',
  imports: [FormsModule, CommonModule],
  templateUrl: './customer-detail-dialog.html',
  styleUrl: './customer-detail-dialog.css',
})
export class CustomerDetailDialog {
  modal = inject(NgbActiveModal)
  httpClient = inject(HttpClient);
  @Input() customerData: any;
  isUpdate: boolean = false;

  CustomerDetails = {
    CustomerId: '',
    FirstName: '',
    LastName: '',
    Email: '',
    Mobile: '',
    RegistrationDate: '',
  };
  ngOnInit() {
   
    if (this.customerData) {
      this.CustomerDetails = { ...this.customerData };
      this.isUpdate = true;
    }
  }

    onSubmit() {
    let apiUrl = 'https://localhost:44397/api/Customer';
    let httpOptions = {
      headers: new HttpHeaders({
        Authorization: 'Aashish-auth-token',
        'Content-Type': 'application/json',
      }),
    };
    if (this.isUpdate) {
      const apiUrl = 'https://localhost:44397/api/Customer';
      this.httpClient.put(apiUrl, this.CustomerDetails, httpOptions).subscribe({
        next: (v) => console.log(v),
        error: (e) => console.error(e),
        complete: () => {
          alert('Customer updated successfully!');
          this.modal.close({ event: 'close' });
        },
      });
    } else {
      const apiUrl = 'https://localhost:44397/api/Customer';
      this.httpClient.post(apiUrl, this.CustomerDetails, httpOptions).subscribe({
        next: (v) => console.log(v),
        error: (e) => console.error(e),
        complete: () => {
          alert('Customer added successfully!');
          this.modal.close({ event: 'close' });
        },
      });
    }
  }
}
