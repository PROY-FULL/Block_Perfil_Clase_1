import { Component, inject, ViewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { ICitas } from '../../Models/Citas';
import { ApiServices } from '../../services/api-services';
import { HistorialClinico } from './historial-clinico/historial-clinico';

@Component({
  selector: 'app-consultas',
  imports: [MatFormFieldModule,
    MatInputModule,
    MatTableModule,
    MatSortModule,
    MatPaginatorModule,
    MatIconModule,
    MatIconModule],
  templateUrl: './consultas.html',
  styleUrl: './consultas.css',
})
export class Consultas {
  readonly dialog = inject(MatDialog);
  displayedColumns: string[] = ['acciones', 'idCita', 'paciente', 'medico', 'fechaCita', 'estado', 'motivoConsulta'];
  dataSource: MatTableDataSource<ICitas> = new MatTableDataSource()

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;
  constructor(private apiService: ApiServices) {

  }

  ngOnInit(): void {
    this.CargarDatos();
  }

  CargarDatos() {
    this.apiService.get('/Citas/citas-medicas').subscribe({
      next: (response: any[]) => {
        this.dataSource.data = response;
      },
      error: (error: any) => {
        console.log('Error al consumir la API:', error);
      }

    });
  }

  applyFilter(event: Event) {
    const filterValue = (event.target as HTMLInputElement).value;
    this.dataSource.filter = filterValue.trim().toLowerCase();

    if (this.dataSource.paginator) {
      this.dataSource.paginator.firstPage();
    }
  }

  openDialog(element: any) {
    const dialogRef = this.dialog.open(HistorialClinico, {
      data: { retult: element },
      width: '50%',
      height: '85%',
      minWidth: '90%',
      minHeight: '90%',
      disableClose: true,
      panelClass: 'dialog-pantalla-completa'

    });
  }
}
