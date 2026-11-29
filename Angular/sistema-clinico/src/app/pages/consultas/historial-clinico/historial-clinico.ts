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
import { FOCUS_TRAP_INERT_STRATEGY } from '@angular/cdk/a11y';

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
  consultaForms: FormGroup;

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  constructor(@Inject(MAT_DIALOG_DATA) private data: any, private fb: FormBuilder,
    private dialog: MatDialogRef<HistorialClinico>
    , private apiService: ApiServices) {

    console.log(data)
    this.consultaForms = this.fb.group({
      IdCita: [0],
      IdPaciente: [0],
      IdDoctor: [0],
      Sintomas: [''],
      MotivoConsulta: [''],
      Diagnostico: [''],
      Observaciones: [''],
      InstruccionesGenerales: ['']
    });

    this.medicamentosForms = this.fb.group({
      NombreMedicamento: ['', Validators.required],
      Dosis: ['', Validators.required],
      Frecuencia: ['', Validators.required],
      IndicacionesEspeciales: ['', Validators.required],
    });

  }

  agregarMedicamento() {

    if (this.medicamentosForms.invalid) {
      this.medicamentosForms.markAsTouched();
      return;
    }

    const nuevomedicamento: DetalleMedicamento = this.medicamentosForms.value;

    this.dataSource.data = [...this.dataSource.data, nuevomedicamento];

    this.medicamentosForms.reset();


  }

  eliminarMedicamento(index: number) {
    const datosActuales = [...this.dataSource.data];
    datosActuales.splice(index, 1); // (inicio,catidad)

    this.dataSource.data = datosActuales;

  }

  guardar() {
    if (this.consultaForms.invalid) {
      this.consultaForms.markAllAsTouched();
      alert('Por favor complete los datos obligatiorios del paciente y la consulta');
      return;
    }

    if (this.dataSource.data.length === 0) {
      alert('Debe agregar al menos un medicamento a la receta.');
      return;
    }

    this.consultaForms.patchValue({
      IdPaciente: this.data.result.idPaciente,
      IdCita: this.data.result.idCita,
      IdDoctor: this.data.result.idDoctor
    });


    const datosConsulta = {
      ...this.consultaForms.value,
      Detalles: this.dataSource.data
    };


    this.apiService.post('/Consulta', datosConsulta).subscribe({
      next: (res) => {
        console.log('Registro exitoso');
        this.closeDialog();
      }, error: (error) => {
        console.error('Error al guardar la consulta');
      }
    })



  }
  closeDialog() {
    this.dialog.close('close');
  }
}
