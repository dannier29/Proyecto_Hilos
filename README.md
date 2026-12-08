# Proyecto de Hilos

Aplicación de escritorio en C# y Windows Forms que demuestra el uso de tres hilos de trabajo. Los cálculos se ejecutan en paralelo y los hilos envían los resultados al hilo de la interfaz mediante `Invoke`.

## Requisitos

- Windows.
- Visual Studio con la carga de trabajo **Desarrollo de escritorio de .NET**.
- Paquete de destino de **.NET Framework 4.7.2**.

## Compilar y ejecutar

1. Abra `Proyecto1_Hilos.sln` en Visual Studio.
2. Seleccione **Compilar > Compilar solución**.
3. Presione **F5** para ejecutar con depuración o **Ctrl + F5** para ejecutar sin depuración.

## Uso

Pulse **Iniciar** para ejecutar los tres cálculos:

| Hilo | Resultado |
| --- | --- |
| Multiplicación | Recorre los números del 1 al 20, muestra si el número actual es par o impar y genera su tabla del 1 al 10. |
| Factoriales | Calcula los factoriales de los diez números impares, del 1 al 19. |
| Potencias | Calcula los cuadrados de los diez números pares, del 2 al 20. |

La ejecución tarda aproximadamente 20 segundos. Puede volver a pulsar **Iniciar** cuando se habilite el botón. Si pulsa **Salir** durante el cálculo, el formulario solicita la detención de los hilos y se cierra cuando terminan.

## Integrantes

- Dannier Marín Pérez
- Ubaldo Antonio Bermúdez Carrera
- Kevin José Cambronero Marín
- Marco Bonilla Bermúdez
