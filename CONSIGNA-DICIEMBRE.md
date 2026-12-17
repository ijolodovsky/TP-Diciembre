# Taller de Programación 2 — Escuela ORT Sede Almagro
## TP Diciembre — Segunda instancia: Alquiler de bicicletas

**Tiempo:** 1 hora · **Sin IA / sin Copilot**

Hoy seguimos trabajando sobre **tu proyecto**. No empezamos de cero: tomamos lo que hiciste, arreglamos algunas cosas que impedían que funcionara y te dejamos marcado qué falta para terminarlo.

---

## 1. Qué le cambiamos a tu trabajo y por qué

### Base de datos

Tu script con las tablas `Bicicleta` y `Alquiler` sigue igual. Las claves primarias y la clave foránea estaban bien.
Agregamos un script nuevo, **script cambios profe.sql**, que tenés que correr **después** del tuyo. Hace dos cosas:

- **Cambia `Disponible` de `varchar(50)` a `BIT`.** En tu modelo `Disponible` es `bool`. En SQL Server el tipo que corresponde a un `bool` es `BIT` (0 = false, 1 = true). Con un `varchar`, C# no puede convertir el dato y además no podés filtrar bien por disponibilidad.
- **Inserta 3 bicicletas de ejemplo.** La consigna lo pedía (punto 2.c) y sin datos no se puede probar nada.

### Models/BD.cs

- **`AgregarAlquiler`:**
  - Le faltaba un `;` al final de `connection.Execute(...)`, así que el proyecto **no compilaba**.
  - El INSERT decía `INSERT INTO Alquileres`, pero tu tabla se llama `Alquiler`. Iba a fallar al guardar.
- **Método nuevo `ObtenerBicicleta(int id)`:** trae una sola bicicleta por su Id. Lo vas a usar en la Parte 2.

### Controllers/HomeController.cs

- **`CrearAlquiler`:**
  - Le pusimos **`[HttpPost]`**, porque recibe datos de un formulario que **modifica** la base.
  - Cambiamos `return View("Index")` por **`return RedirectToAction("Index")`**. Con `View("Index")` se mostraba la vista sin pasar por la acción `Index`, entonces `ViewBag.lista` llegaba vacío y la página se rompía. Con `RedirectToAction` se vuelve a ejecutar `Index`, que sí carga la lista.

### Views/Home/Index.cshtml

- Tu `<form>` quedó abierto y faltaban cerrar varios `div`, así que la vista **no compilaba**. Cerramos los tags y dejamos el form vacío para que lo completes vos.
- Arriba del listado agregamos un lugar para mostrar `ViewBag.mensaje` (lo vas a usar en la Parte 2).

### Cosas nuevas que te dejamos hechas

- La vista **Views/Home/Alquileres.cshtml**, con la tabla de alquileres.
- El link "Alquileres" en el menú.
- Un poco de CSS para la tabla y el mensaje de error.

---

## 2. Qué tenés que hacer

En el código vas a encontrar comentarios `===== PARTE X =====` que te marcan dónde escribir.

**Antes de empezar:** corré tu script SQL y después **script cambios profe.sql**. Ejecutá el proyecto y fijate que se vean las bicicletas.

### Parte 1 — Formulario de alquiler (Views/Home/Index.cshtml)

Completá el `<form>`. Tiene que tener:

- Un input de texto para el **nombre del cliente**.
- Un **select** con las bicicletas disponibles. Armalo recorriendo `ViewBag.lista`, igual que hiciste para el listado. Cada opción tiene que enviar el **Id** de la bicicleta y mostrar **marca y modelo**.
- Un input numérico para la **cantidad de horas**.
- Un botón para enviar.

> Ojo: el `name` de cada input tiene que coincidir con los parámetros de tu acción `CrearAlquiler(string nombre, int Id, int cantHoras)`.

✅ **Para probarlo:** registrá un alquiler y fijate en SQL Server que aparezca en la tabla `Alquiler`.

### Parte 2 — Verificar disponibilidad (BD.cs + HomeController)

La consigna pide mostrar solo las bicicletas disponibles, verificar antes de guardar que la bicicleta esté disponible y, después de alquilarla, marcarla como no disponible.

**a)** Hoy tu método `ObtenerBicicletas` trae **todas** las bicicletas, estén disponibles o no. Cambialo para que traiga solo las disponibles.
Pista: no hace falta tocar el C#, alcanza con **agregarle algo a la query**. Acordate de que `Disponible` ahora es `BIT`: 1 = disponible, 0 = no disponible.

**b)** En `BD.cs`, escribí el método `public void MarcarNoDisponible(int id)`.
Tiene que hacer un `UPDATE` que ponga `Disponible = 0` en la bicicleta con ese Id. Tomá como guía tu método `AgregarAlquiler`.

**c)** En `CrearAlquiler`:

1. Traé la bicicleta con `bd.ObtenerBicicleta(Id)`.
2. **Si está disponible:** registrá el alquiler, marcala como no disponible y redirigí al Index.
3. **Si no está disponible:** guardá un mensaje en `ViewBag.mensaje`, volvé a cargar `ViewBag.lista` y devolvé `View("Index")`.

✅ **Para probarlo:** alquilá una bici. Tiene que desaparecer de la lista de disponibles.

### Si te sobra tiempo

#### Opcional 1 — Consulta de alquileres (BD.cs + HomeController)

**a)** En `BD.cs`, escribí el método `public List<Alquiler> ObtenerAlquileres()`.
Tiene que traer todos los registros de la tabla `Alquiler`. Tomá como guía tu método `ObtenerBicicletas`.

**b)** En `HomeController`, escribí la acción `Alquileres()`. Tiene que:

- Traer los alquileres desde la BD.
- Guardarlos en `ViewBag.alquileres`.
- Devolver la vista. La vista ya está hecha.

✅ **Para probarlo:** entrá a "Alquileres" desde el menú y fijate que aparezcan los alquileres que registraste.

#### Opcional 2 — Listado más prolijo

En el listado de bicicletas del Index hoy se muestran el Id y el valor de `Disponible`. La consigna pide mostrar **marca y modelo**. Dejalo más prolijo, por ejemplo con una lista o una tabla.

---

## 3. Para charlar al final

1. En tu proyecto, ¿qué hace el Controller, qué hace el Model y qué hace la View?
2. ¿Por qué el formulario usa `method="post"`?
3. ¿Para qué sirve la clave foránea `BicicletaId` en la tabla `Alquiler`?
4. ¿Qué diferencia hay entre `return View("Index")` y `return RedirectToAction("Index")`?
