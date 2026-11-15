import { Component, Inject, ViewChild } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatToolbarModule } from '@angular/material/toolbar';
import { ApiServices } from '../../../services/api-services';
import { MatButtonModule } from '@angular/material/button';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatAccordion, MatExpansionModule } from '@angular/material/expansion';
import { provideNativeDateAdapter } from '@angular/material/core';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { ICitas } from '../../../Models/Citas';
import { DetalleMedicamento } from '../../../Models/DetalleMedicamento';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-historial-clinico',
  imports: [
    MatTableModule,
    MatToolbarModule,
    MatIconModule,
    MatButtonModule,
    MatExpansionModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatDatepickerModule, MatPaginatorModule,
    ReactiveFormsModule],
  providers: [provideNativeDateAdapter()],
  templateUrl: './historial-clinico.html',
  styleUrl: './historial-clinico.css',
})
export class HistorialClinico {
  titulo: string = "Datos de la Consulta"
  displayedColumns: string[] = ['nombreMedicamento', 'dosis', 'frecuencia', 'indicacionesEspeciales', 'acciones'];
  dataSource: MatTableDataSource<DetalleMedicamento> = new MatTableDataSource()
  medicamentosForms: FormGroup;

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  constructor(@Inject(MAT_DIALOG_DATA) private data: any, private fb: FormBuilder,
    private dialog: MatDialogRef<HistorialClinico>
    , private apiService: ApiServices) {

    this.medicamentosForms = this.fb.group({
      NombreMedicamento: ['', Validators.required],
      Dosis: ['', Validators.required],
      Frecuencia: ['', Validators.required],
      IndicacionesEspeciales: ['', Validators.required],
    });

  }

  agregarMedicamento() {
    console.log(this.medicamentosForms.value)
    if (this.medicamentosForms.invalid) {
      this.medicamentosForms.markAsTouched();
      return;
    }

    const nuevomedicamento: DetalleMedicamento = this.medicamentosForms.value;

    this.dataSource.data = [...this.dataSource.data, nuevomedicamento];

  }

  eliminarMedicamento(index: number) {

  }

  guardar() {

  }
  closeDialog() {
    this.dialog.close('close');
  }
}
