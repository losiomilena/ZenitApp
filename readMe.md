#### **======	ZENIT HABIT APP	======**

Nombre: significa el punto mas alto

Es una aplicación que te ayuda a incorporar habitos a tu rutina.

Puedes añadir los habitos que desees realizar e ir marcando a diario si hoy ya los has hecho o no. Repitiendolo varios días puedes generar una racha para saber cuantos días seguidos llevas cumpliendo tu objetivo.

Cada dia que completes se añadira un 4.76% al proceso del habito, por lo que llegarías al 100% en 20 días. Porque es esto? Porque "La regla de los 20 días sostiene que se requieren 20 días consecutivos para crear o cambiar un hábito, basándose en la idea de que la repetición constante automatiza comportamientos" Segun la universidad Complutense de Madrid, la Escuela de Jovenes Emprendedores y Criteria Argentina.

También te dará un progreso general que incluye:

* Racha máxima
* Cumplimiento (100% si has completado todos tus habitos el dia de hoy)
* Habitos activos (la cantidad de habitos que subiste a la plataforma)
* Dias activos (desde que comenzaste a subir y completar)



Y para poder ver tu progreso mas visualmente también se muestra un calendario que incluye los habitos realizados cada dia.



Finalmente abajo tenes la gestión de habitos para añadir, eliminar o completar por hoy. Estos se muestran debajo en una lista.





###### \----	SE PUEDE:	----

* Crear habitos y eliminar
* Marcar habitos como completados
* Sistema de rachas
* Visualización del progreso
* Calendario mensual
* Estadísticas de habitos

###### 



###### \----	TECNOLOGIAS QUE SE USARON:	----



* ASP.NET CORE WEB API para la creación del código del backend. Yo utilice Visual Studio para desarrollarlo.
* Entity FrameWork Core para no tener que escribir SQL y utilizar C# en la creación de la base de datos. Es un ORM (Object-Relational Mapping o Mapeo Objeto-Relacional). Esto me ayudo a interactuar con la base de datos usando programación orientada a objetos
* PostgreSQL como base de datos. Docker como contenedor donde corre PostgreSQL. En vez de instalar la base de datos manualmente hice "docker-compose up" 
* HTML, css y JavaScript para desarrollar el front. Yo lo hice en Visual Studio Code. Para eso cree 3 archivos, uno para cada uno. En el .js Conecte la API
* Chart.js para usar una librería con mas graficos interactivos y con mas adaptabilidad al tamaño de la pantalla. 



Resumen:

&#x20;

&#x09;FRONTEND (HTML, CSS, JAVASCRIPT)

&#x09;		|

&#x09;     API (ASP.NET CORE WEB)

&#x09;		|

&#x09;   BASE DE DATOS (PostgreSQL)

###### 



###### \----	ESTRUCTURA:	----

###### \-

>> CONTROLLERS:

Esto es para la lógica de la API

Es el mas importante ya que hace el get, post, delete, etc. y realiza acciones como calcular la racha



>> DATA:

Conexión con el SQL y define tablas



>> MODELS:

Es lo que define un habito o un dia completado con el habito y la fecha



>> DTOS:
Es como se envían los datos al frontend



>> PROGRAM:

El Main. Activa los controllers, swagger, etc. y conecta la base de datos. Ademas muestra el front.



>>dOCKER-COMPOSE.YML

lO USE PARA LEVANTAR EL PostgreSQL





###### \----	COMO EJECUTAR EL PROYECTO:	----

Levantar la base de datos con el comando: docker-compose up -d

Ejecutar el backend

Abrir la aplicación con la dirección que marca la consola: https://localhost:7149

Si queres v er el Swagger: https://localhost:7149/swagger/index.html





\----	EXTRA:	----
El frontEnd esta en wwwroot
---

PostgreSQL corre en Docker. En vez de instalarlo haco docker-compose up y el Docker lo descarga, configura, ejecuta, abre el puerto y crea la base de datos (ejecuto el paquete con todo adentro).

Las migraciones se guardaron automáticamente pero las hice para guardar los cambios de los modelos en el SQL automáticamente.  Básicamente sin ellas, si cambio Habit, tendría que ir a la base de datos y escribir manualmente el cambio en las columnas. Con ellas se hace automáticamente: 

&#x09;dotnet ef migrations add InitialCreate 

&#x09;dotnet ef database update 

y cada vez que hacia un cambio: 

&#x09;dotnet ef migrations add AddStreakAndCreatedAt

&#x09;dotnet ef database update







