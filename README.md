<div align="center">
  <h1>🌱 Greenstagram</h1>
  <h3>Aplicación web para la gestión y difusión de iniciativas medioambientales</h3>
  <p><em>Desarrollada por <strong>Los Arbolitos</strong> — ETSISI, Universidad Politécnica de Madrid (Curso 2026-2027)</em></p>

  ![ASP.NET MVC](https://img.shields.io/badge/ASP.NET-MVC-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
  ![C#](https://img.shields.io/badge/C%23-Visual%20Studio-239120?style=for-the-badge&logo=csharp&logoColor=white)
  ![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
  ![Azure DevOps](https://img.shields.io/badge/Azure%20DevOps-Scrum-0078D7?style=for-the-badge&logo=azuredevops&logoColor=white)
  ![UPM](https://img.shields.io/badge/UPM-ETSISI-1B5E20?style=for-the-badge)
</div>

---

## 📖 Descripción del Proyecto

**Greenstagram** nace como proyecto práctico para la asignatura **Ingeniería del Proceso Software y Construcción (IPS)** en la **Escuela Técnica Superior de Ingeniería de Sistemas Informáticos (ETSISI - UPM)**[cite: 3, 4].

El objetivo es centralizar, gestionar y dar visibilidad a las iniciativas de sostenibilidad medioambiental desarrolladas en la escuela[cite: 4]. La plataforma permite a los miembros autorizados dar de alta, editar, consultar y eliminar sus propios recursos (CRUD autenticado), mientras que cualquier visitante puede explorar los contenidos y dejar su valoración y opinión sin necesidad de registro[cite: 5].

> **Grupo de clase:** `IWM31GAgiles12`  
> **Organización:** Los Arbolitos (`more life`)  
> **Producto:** Greenstagram (`By ETSISI`)[cite: 1]

---

## ✨ Funcionalidades Principales

La aplicación gestiona **6 tipos de recursos medioambientales** y un módulo de **valoraciones comunitarias**:

| Módulo | Descripción |
| :--- | :--- |
| 🔧 **Recursos HW** | Sensores, actuadores, estaciones meteorológicas, placas fotovoltaicas, puntos de recarga, etc. (ubicación, fabricante, magnitudes, fechas). |
| 💻 **Demostradores y Analizadores SW** | Herramientas software de sostenibilidad, tecnologías utilizadas, resultados y recursos HW asociados. |
| 🎓 **TFT (Trabajos Fin de Titulación)** | TFG, TFM y Tesis Doctorales con autor, director/es, año, resumen y enlace al repositorio digital de la UPM. |
| 📅 **Actividades** | Carreras, hackatones, ferias o foros medioambientales con fecha, destinatarios, requisitos y enlace de registro. |
| 🎥 **Vídeos** | Material audiovisual con duración (`MM:SS`), autor/es, resumen y enlace de visualización. |
| 📰 **Noticias** | Artículos y novedades sobre sostenibilidad en el entorno académico. |
| ⭐ **Valoraciones y Opiniones** | Sistema abierto para que cualquier usuario vote y opine sobre los recursos, mostrando la nota media y el total de votos.[cite: 1, 4, 5] |

### Extras Implementados
* **Identidad visual unificada:** Paleta verde corporativa (*Greenstagram*) en todas las vistas y barra de navegación con iconos.
* **Control de acceso dinámico:** Los visitantes no autenticados pueden consultar los recursos, pero los botones CRUD se ocultan automáticamente. Asimismo, los botones de *Editar* y *Eliminar* solo aparecen si el recurso pertenece al usuario autenticado.
* **Mejoras de UX/UI:** Mensajes de estado vacío cuando no hay registros, selector de calendario (`dd/MM/yyyy`), validación de campos obligatorios (`required`), formato de duración `MM:SS` y resumen visual de la puntuación media y total de votos en cada ficha.[cite: 1]

---

## 🛠️ Tecnologías y Herramientas

* **Backend:** Visual C#, ASP.NET MVC (.NET)
* **Base de datos:** SQL Server / LocalDB con Entity Framework (Migraciones)
* **Servidor de pruebas:** IIS Express (ejecución en local)
* **Gestión Ágil:** Azure DevOps (Boards, Taskboard, Capacity, Burndown Chart)
* **Control de versiones:** Git / GitHub / Azure Repos
* **Técnicas de colaboración:** Miro (*El barco de vela*), Planning Poker, Dot Voting, WhatsApp (*Daily Meetings*)[cite: 1, 5]

---

## 🔄 Metodología Ágil (Scrum)

El desarrollo se ha planificado en **2 Sprints de una semana** más una fase inicial de definición (*Sprint 0*), aplicando técnicas ágiles reales[cite: 1, 5]:

* **Priorización del Product Backlog:** `Dot Voting` (aplicando la Regla 1/3).
* **Estimación y Reestimación:** `Scrum Poker (Planning Poker)`.
* **Seguimiento:** 2 *Daily Meetings* por sprint, gestión de capacidad (`DHD` y velocidad) y control de evolución mediante *Taskboard* y *Burndown Chart* en Azure DevOps.[cite: 1]

| Iteración | Periodo | Objetivo Principal | Scrum Master | Retrospectiva |
| :--- | :--- | :--- | :--- | :--- |
| **Sprint 0** | 25 nov – 1 dic 2026 | Definición, priorización y estimación del *Product Backlog*. | José Ramón Jusué | — |
| **Sprint 1** | 2 dic – 9 dic 2026 | 1ª versión funcional con CRUD básico de los 6 recursos (sin valoración ni filtrado). | Yifei Zheng | *El barco de vela* (Miro) |
| **Sprint 2** | 10 dic – 16 dic 2026 | Filtrado por usuario autenticado, rediseño *frontend* completo y sistema de valoraciones. | Jose Ángel Hernández | Técnica *`+ / - / ?`* (14 pts)[cite: 1, 5] |

---

## 👥 Equipo de Desarrollo ("Los Arbolitos")

El equipo trabajó organizado en tres parejas de desarrollo[cite: 1]:

* **Pareja 1:** Jiling Li & Yifei Zheng
* **Pareja 2:** Sofía Merino Fernández & Imanol Navarrete Hurtado
* **Pareja 3:** Jose Ángel Hernández Garnacho & José Ramón Jusué Zavala[cite: 1]

1. **Clonar el repositorio:**
   ```bash
   git clone <URL_DEL_REPOSITORIO>
