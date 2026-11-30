# SERLEV COMPUTERS - Sistema de Gestión de Servicio Técnico

Sistema de escritorio desarrollado en C# para la gestión integral de un taller de servicio técnico de PC. Permite registrar órdenes, gestionar clientes, administrar presupuestos y generar comprobantes impresos con el logo de la empresa.

## 📋 Características principales

- **Gestión de Órdenes:** Registro completo de datos del cliente y del equipo (marca, modelo, serial, accesorios, clave).
- **Fallas y Reparaciones:** Detalle de la falla reportada, observaciones y reparación realizada.
- **Gestión de Presupuestos:** Cálculo automático de la resta a pagar (Presupuesto - Abono).
- **Estados de Reparación:** Clasificación de la orden (Por Revisar, Pendiente, En Reparación, Reparado, Entregado, Sin Reparación).
- **Fotos del Equipo:** Carga y almacenamiento de hasta 3 fotos por orden directamente en la base de datos.
- **Historial y Búsqueda:** Búsqueda rápida de órdenes por número o por nombre del cliente.
- **Impresión Profesional:** Generación de tickets en formato A4 con logo centrado, datos del cliente, detalles del equipo y condiciones legales del servicio.
- **Portabilidad:** La aplicación es autocontenida y puede ejecutarse desde un pendrive sin necesidad de instalar .NET en la PC de destino.

## 🛠️ Tecnologías Utilizadas

- **Lenguaje:** C# (.NET 11)
- **Interfaz Gráfica:** Windows Forms
- **Base de Datos:** SQLite (Microsoft.Data.Sqlite)
- **Impresión:** System.Drawing.Printing
- **Entorno de Desarrollo:** Eclipse (con plugin aCute) y Visual Studio Code.

## 🚀 Cómo ejecutar el proyecto

1. Clonar el repositorio:
   ```bash
   git clone https://github.com/juanlevrero31/SerlevComputers-Eclipse.git

2. Abrir la carpeta del proyecto en tu IDE (Visual Studio Code o Eclipse).
3. Restaurar los paquetes de NuGET
   dotnet restore
4. Ejecutar la aplicación
   dotnet run
