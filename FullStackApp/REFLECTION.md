# Reflexión

Copilot fue útil como asistente para transformar el código base en una integración full-stack coherente. Ayudó a generar la llamada `HttpClient`, a estructurar la deserialización JSON y a identificar los puntos donde debía añadirse CORS.

Los problemas principales fueron una ruta API incorrecta, el origen CORS del cliente y una respuesta JSON que no coincidía con el modelo del front-end. La solución fue estabilizar el contrato con `/api/productlist`, usar propiedades `id`, `name`, `price`, `stock` y `category`, y manejar explícitamente errores HTTP/JSON en la interfaz.

La estructura JSON se validó mediante tipos de dominio (`Product` y `Category`) y una respuesta tipada. El rendimiento se optimizó evitando crear datos aleatorios por petición, reutilizando un arreglo estático de productos y usando `ResponseHeadersRead` para comenzar la lectura de la respuesta antes de completar la transferencia.

Aprendí que Copilot es más eficaz cuando se le dan requisitos concretos, se revisa el código generado y se valida con compilación y pruebas reales. En desarrollo full-stack, el contrato de API, los puertos, CORS y la configuración del cliente deben revisarse juntos; una respuesta aparentemente correcta puede fallar si cualquiera de esos límites no coincide.
