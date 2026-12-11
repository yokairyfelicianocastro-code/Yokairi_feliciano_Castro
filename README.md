# Yokairi_feliciano_Castro(2025-0626)
Examen final
# Descpricion del Programa
Este programa lleva el control del inventario de un producto en el almacén "La Económica", permitiendo registrar entradas y salidas, calcular el valor del inventario y avisar cuando hay que reponer mercancía
# Datos de entrada
Código de 3 dígitos, nombre del producto, costo, existencia inicial y stock mínimo.
Cantidad de movimiento y tipo de operacion entrada o salida
# proceso
Valida cada campo con ErrorProvider y muestra mensajes de alerta con MessageBox si hay errores,falta registrar el producto o se necesita confirmación,
Bloquea los datos del producto al registrarlo, suma o resta la existencia según el movimiento sin permitir salidas mayores a lo disponible, calcula el valor existencia × costo y revisa si toca reponer 
# Salida  
Muestra en pantalla la existencia actual y el valor del inventario en peso dominicano, junto con las alertas correspondientes y la opción de limpiar para un nuevo producto o salir
# Ejecucion del Programa:


# Esteme sistema fue creado en visual estudio en el lenguaje C#
