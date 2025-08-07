import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClientModule, HttpClient } from '@angular/common/http';

import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatListModule } from '@angular/material/list'; // ✅ use list instead of chips
import { MatExpansionModule } from '@angular/material/expansion';

@Component({
  selector: 'app-resume-analyzer',
  standalone: true,
  templateUrl: './resume-analyzer.component.html',
  styleUrls: ['./resume-analyzer.component.scss'],
  imports: [
    CommonModule,
    FormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatProgressSpinnerModule,
    MatExpansionModule,
  ],
})
export class ResumeAnalyzerComponent {
  jobDescription = '';
  files: File[] = [];
  results: any[] = [];
  loading = false;

  constructor(private http: HttpClient) {}

  onFileSelected(event: any) {
    this.files = Array.from(event.target.files);
  }

  analyze() {
    const formData = new FormData();
    formData.append('jobDescription', this.jobDescription);
    this.files.forEach((file) => {
      formData.append('resumes', file, file.name);
    });

    this.loading = true;
    this.http
      .post<any[]>('https://localhost:7041/Resume/analyze', formData)
      .subscribe({
        next: (data) => {
          this.results = data;
          this.loading = false;
        },
        error: (err) => {
          console.error(err);
          alert('Error analyzing resumes.');
          this.loading = false;
        },
      });
  }
}
