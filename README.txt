Requisitos para usar la aplicación

1.- Primero correr el archivo Escuela.sql

2.- correr la aplicación de la api, y agregar /swagger después del puerto donde se haya asignado

3.- Crear dos escuelas en el endpoint POST /api/escuelas, esa respuesta regresa el id de la escuela para futuros inserciones 

4.- si quiere ver que escuelas hay para saber el id de la escuela, se va al endpoint GET /api/Escuelas

5.- Crear profesor (usar un id existente e la escuela) POST /api/profesores

6.- Crear un alumno POST /api/alumnos

7.- consuktar los alumnos para saber el id GET /api/Alumnos

7.- inscribir/ cambiar un alumno a una escuela POST /api/alumnos/{id}/inscribir/{escuelaId} id es el id del alumno

8.- volver al endpoint de GET /api/Alumnos para ver que ese alumno ya tiene un escuelaId diferente

9.- Usar el paso 6, crear otro alumno para asignarlos a un profesor

10. Asignar los id de los alumnos al id del profesor en el endpoint POST /api/Profesores/{id}/asignar-alumnos

11. Para ver que alumnos tiene cada profesor, nos vamos al endpoint GET /api/Profesores/{id}/alumnos donde ponemos el id como el id del profesor

12.- Para saber que profesor es de cada escuela y de esa escuela que alumnos tiene es GET /api/Profesores/{id}/escuela-y-alumnos donde el id es el id del profesor

13.- si queremos actualizar una escuela es PUT /api/escuelas/{id} donde el id es el escuelaid

14 .- si queremos actualizar un profesor PUT /api/profesores/{id} donde id es el id del profesor

15.- si queremos actualizar un alumno es PUT /api/alumnos/{id}

16.- Quitar relación profe–alumno DELETE /api/profesores/{id}/desasignar/{alumnoId}  id es el id del profesor y alumnoid es el id del alumno

17.- si se requiere eliminar cualquiera
	DELETE /api/escuelas/{id}

	DELETE /api/profesores/{id}

	DELETE /api/alumnos/{id}
