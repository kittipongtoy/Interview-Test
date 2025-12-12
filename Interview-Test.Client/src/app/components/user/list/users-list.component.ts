import { Component, OnInit } from "@angular/core";
import { CommonModule } from "@angular/common";
import { FormsModule } from "@angular/forms";

import { DataTablesModule } from "angular-datatables";
import { Config } from "datatables.net";
import { HttpClient, HttpHeaders } from "@angular/common/http";
import { Router } from "@angular/router"; 

@Component({
  standalone: true,
  selector: "app-users-list",
  imports: [CommonModule, FormsModule, DataTablesModule],
  templateUrl: "./users-list.component.html",
})
export class UsersListComponent implements OnInit {
  constructor(private http:HttpClient, private router:Router) {}

  dtOptions: Config = {};

  ngOnInit(): void {
    this.dtOptions = {
      processing: true,
      serverSide: true,
      paging: true,
      searching: true,
      ordering: true,
      ajax: (dataTablesParameters: any, callback: (data: any) => void) => {
      const headers = new HttpHeaders({ "x-api-key": "<your hash sha512 x-api-key>" });
        this.http
          .post<{ draw: number; recordsTotal: number; recordsFiltered: number; data: any[] }>(
            "https://localhost:44375/gateway/User/GetUserList",
            dataTablesParameters,
            { headers }
          )
          .subscribe({
            next: (resp) => callback(resp),
            error: (err) => console.error(err)
          });
      },
      columns: [
        { data: "userId", title:"UserId" },
        { data: "userName", title:"Username" },
        { data: "name", title:"Name" },
        { data: "age", title:"Age" },
        { data: "roles", title:"#Roles" },
        { data: "permissions", title:"#Permissions" },
        {
          title: 'Detail',
          data: 'id',
          orderable: false,
          searchable: false,
          render: (row) => {
            return `
              <a href="javascript:void(0)" class="btn btn-primary btn-sm view-btn" data-id="${row}" >
                View
              </a>
            `;
          }
        }
      ]
    };
  }

  ngAfterViewInit() {
    $(document).on('click', '.view-btn', (event) => {
      const id = $(event.currentTarget).data('id');
      this.view(id);
    });
  }

    view(id: any) {
    this.router.navigate(['/users', id]);
  }
}
