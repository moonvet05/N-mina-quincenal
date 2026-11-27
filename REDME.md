
# Nómina Quincenal

**Nombre:** Thomas Jesús Guerrero Vizcaíno  
**Matrícula:** 2026-0953  



---

## 1. Descripción del programa

Nómina Quincenal es un programa realizado en C# con Windows Forms. 

El programa permite escribir el nombre del empleado, seleccionar su contrato y cargo, colocar las horas que trabajó y marcar si recibe el incentivo de transporte.

Después de introducir los datos, el programa realiza los cálculos y muestra el pago neto de cada empleado. También permite consultar un resumen con los totales de todos los empleados registrados.

## 2. Datos de entrada

Para utilizar el programa se deben introducir los siguientes datos:

- Nombre del empleado.
- Tipo de contrato: Fijo o Temporal.
- Cargo del empleado: Auxiliar, Técnico, Supervisor o Gerente.
- Horas trabajadas durante la quincena.
- Indicar si recibe incentivo de transporte.

**Tarifas según el cargo:**

Auxiliar  RD$ 180 
Técnico  RD$ 250 
Supervisor  RD$ 350 
Gerente  RD$ 500 

## 3. Proceso

El programa realiza los cálculos siguiendo estos pasos:

1. Primero verifica que los datos del empleado estén completos.
2. Busca la tarifa correspondiente al cargo seleccionado.
3. Calcula el salario regular, tomando en cuenta un máximo de 88 horas.
4. Si el empleado trabaja más de 88 horas, calcula las horas extras con un 35 % adicional.
5. Si tiene seleccionado el transporte, agrega RD$ 1,500.
6. Suma el salario regular, las horas extras y el incentivo para obtener el salario bruto.
7. Si el empleado tiene contrato fijo, se descuentan AFP (2.87 %) y SFS (3.04 %).
8. Si el contrato es temporal, no se realizan esas deducciones.
9. Finalmente, resta las deducciones al salario bruto para obtener el pago neto.
10. Guarda el empleado en la lista y actualiza los totales de la nómina.

## 4. Datos de salida

Al utilizar el programa se pueden visualizar los siguientes resultados:

Empleados registrados en la lista.
Nombre y cargo de cada empleado.
Pago neto de cada empleado.
Cantidad de empleados registrados.
Total bruto de la nómina.
Total de las deducciones.
Total neto que corresponde pagar.



## 5. Controles utilizados

Para realizar este programa utilicé los siguientes controles de Windows Forms:

- **TextBox:** para escribir el nombre y las horas trabajadas.
- **RadioButton:** para elegir el tipo de contrato.
- **ComboBox:** para seleccionar el cargo.
- **CheckBox:** para indicar si el empleado recibe transporte.
- **ListBox:** para mostrar los empleados registrados.
- **Label:** para mostrar los resultados y los totales.
- **Button:** para registrar empleados, mostrar el resumen, limpiar los datos y salir del programa.

---


