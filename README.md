# Sistema de Inventario Farmacéutico

Aplicación de consola desarrollada con C# y .NET para practicar la gestión y validación de existencias de insumos médicos.

## Funcionalidades actuales

- Gestión de cinco productos farmacéuticos.
- Validación de cantidades mediante `int.TryParse`.
- Rechazo de cantidades iguales o menores que cero.
- Comprobación del stock disponible.
- Cálculo del stock restante después de cada compra.
- Mensajes claros cuando no existe stock suficiente.

## Productos disponibles

- Guantes descartables
- Mascarillas quirúrgicas
- Alcohol en gel
- Jeringas descartables
- Gasas estériles

## Tecnologías

- C#
- .NET 10
- Git y GitHub
- SQL Server será incorporado durante el desarrollo

## Cómo ejecutar el proyecto

```bash
git clone https://github.com/Lautarorosa/inventario-farmacia.git
cd inventario-farmacia
dotnet run
