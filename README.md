# Calculadora RPN · ISC-103

Nombre: Jan Osejo  
Número de cuenta: [completar antes de entregar]

API en C# y .NET 10 que evalúa expresiones en notación polaca inversa. Lee los tokens de izquierda a derecha y guarda la expresión, el resultado o el error y el estado de la pila en SQLite.

## Ejecutar el proyecto

Desde la carpeta del repositorio, con el SDK de .NET 10 instalado:

```sh
cd CalculadoraRpn.API
dotnet restore
dotnet build
```

Si el comando `dotnet ef` aún no está instalado:

```sh
dotnet tool install --global dotnet-ef --version 10.0.14
```

Aplica la migración inicial incluida e inicia la API:

```sh
dotnet ef database update
dotnet run --launch-profile http
```

La dirección local es `http://localhost:5104`. La cadena `CalculadoraConnection` en `appsettings.json` indica dónde se crea `Calculadora.db`.

## Rutas

| Verbo | Ruta | Respuesta |
|---|---|---|
| POST | /api/calculadora/evaluar | 200 si es válida o 400 con el motivo del error |
| GET | /api/calculadora/operaciones | 200 con el historial desde la operación más reciente |
| GET | /api/calculadora/operaciones/{id} | 200 con el detalle y sus pasos o 404 si el identificador no existe |
| DELETE | /api/calculadora/operaciones/{id} | 200 al eliminar la operación y sus pasos o 404 si el identificador no existe |
| GET | /api/calculadora/operadores | 200 con los símbolos y sus descripciones |

Envía `{"expresion":"5 1 2 + 4 * + 3 -"}` como JSON a la ruta de evaluación. Debe responder 200 con `data.resultado` igual a 14. Cada respuesta incluye `status`, `message` y `data`. El detalle enumera los pasos en orden. La pila se muestra de la base al tope.

## Revisar las fases

1. **Operadores.** En `Operators`, las cinco operaciones implementan el cálculo mediante `override`. División personaliza su descripción. Potencia usa aritmética decimal y aproxima exponentes fraccionarios de bases positivas mediante raíces sucesivas.
2. **Motor RPN.** `Services/RpnService.cs` interpreta decimales con punto y busca cada operador por símbolo. Al evaluar `10 4 /`, saca primero el divisor 4 y luego aplica la división con 10 como dividendo.
3. **Persistencia.** `Database`, `Entities` y `Migrations` definen la relación entre operaciones y pasos. El servicio guarda también los errores de cálculo. Un cuerpo vacío, una expresión en blanco o una entrada de más de 200 caracteres recibe un 400 de validación antes de llegar al motor.
4. **API.** `CalculadoraController` llama a los servicios. Los DTOs y los mappers determinan qué información se devuelve.

## Probar el examen

Abre `CalculadoraRpn.API.http` con la API en ejecución. Contiene los nueve casos del examen con los resultados esperados. Después consulta el historial, copia el `id` de una operación y asígnalo a `@id` para consultar sus pasos y probar la eliminación. Al consultar nuevamente ese identificador, la respuesta debe ser 404.
