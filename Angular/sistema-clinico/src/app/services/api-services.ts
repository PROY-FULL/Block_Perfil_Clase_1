import { HttpClient, HttpHeaders } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { Observable } from 'rxjs';

@Service()
export class ApiServices {
  private http = inject(HttpClient);
  private apiurl = 'https://localhost:7137/api';

  get(url: string): Observable<any> {
    const token = localStorage.getItem('token');

    const headers = new HttpHeaders({
      'Authorization': 'Bearer ' + token
    })
    return this.http.get(this.apiurl + url, { headers });

    // return this.http.get(this.apiurl + url)
  }

  put(url: string, body: any): Observable<any> {
    return this.http.put(this.apiurl + url, body)
  }

  post(url: string, body: any): Observable<any> {
    return this.http.post(this.apiurl + url, body)
  }
}
