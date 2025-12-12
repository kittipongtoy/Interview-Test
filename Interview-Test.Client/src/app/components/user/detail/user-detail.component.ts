import {Component, OnInit} from '@angular/core';
import {CommonModule} from '@angular/common';

import { Location } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { HttpClient, HttpHeaders  } from '@angular/common/http';

@Component({
    standalone: true,
    selector: 'app-user-detail',
    imports: [CommonModule],
    templateUrl: './user-detail.component.html',
})
export class UserDetailComponent {
  userId!: string;
  user: any;

    constructor(private location: Location,
        private route: ActivatedRoute, private http: HttpClient) {}

   back() {
        this.location.back();
    }

    ngOnInit() {
        this.userId = this.route.snapshot.paramMap.get('id')!;
        this.loadUserDetail();
    }
    

    loadUserDetail() {
        const headers = new HttpHeaders({
            'Content-Type': 'application/json',
            'x-api-key': '<your hash sha512 x-api-key>'
            });

        this.http.get(`https://localhost:44375/gateway/User/GetUserById/${this.userId}`, { headers }).subscribe({
        next: (res) => { this.user = res; },
        error: (err) => console.error(err)
        });
    }
}
