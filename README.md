## Examen Parcial 2

### Descripción Breve de IA

Habra un Player que tendra una mascota, esta mascota esta programado para seguir al Player y conocer el camino a su hogar,
en caso de perder de vista al Player, se quedara quieto esperando a que el Player regrese, en caso de que no regrese el
Player, la mascota regresara a la casa por si mismo, en caso de que no regrese el Player, la mascota se quedara en la casa.

### Procesamiento de IA (Que percibe y como actua)

La mascota percibe en sus alrededores al Player y al Hogar, dependiendo de si detecta al Player o no, tomara una accion con
el tiempo, como seguir al Player, esperar o regresar a casa.

### Dificultades o problemas de desarrollo

Maquina de estados: la dificultad de aqui, es que debido a un trabajo pasado tuve que hacer algunos cambios en los codigos, lo
que me complico a la hora de hacer las transiciones.

Behaviour Tree: lo complicado de aqui fue el poco conocimiento que tenia del tema por lo que tuve que hacer mucha investigacion de
como hacer las transiciones y eso, ademas de un trauma pasado.

### Pequeño analisis de en este caso que arquitectura funciona mejor y por que.

En mi opinion personal, senti que funciona mejor la de maquinas de estados, debido a que lo senti mas simple y mas efectivo, por lo
que no fue tan complicado hacerlo, asignar las transiciones y condiciones fue un poco tedioso pero sencillo.

### Diagramas

Behaviour Tree

![alt text](image-1.png)

Maquina de estado

![alt text](image-2.png)