
# DeliveryRoutes - Taller 6: Archivos planos y grafos

Programa de consola en C# (.NET) que lee el mapa de una ciudad (`city.txt`) y la lista de paquetes (`packages.txt`) y arma la ruta más corta que encuentra para que un domiciliario recoja y entregue los 30 paquetes, indicando paso a paso a dónde ir, qué hacer en cada punto y cuántos kilómetros recorre en total.

## Cómo ejecutarlo

Desde la carpeta del proyecto:

```
dotnet build
dotnet run -- city.txt packages.txt D
```

Los tres argumentos son: archivo del mapa, archivo de paquetes y posición inicial. Si se ejecuta sin argumentos (`dotnet run`), el programa pide por consola las dos rutas y la posición inicial.

Para el ejemplo pequeño:

```
dotnet run -- city_mini.txt packages_mini.txt A
```

## Estructura

```
DeliveryRoutes/
|-- Program.cs            <- lee argumentos o consola, llama al backend e imprime
|-- city.txt, packages.txt, city_mini.txt, packages_mini.txt
|-- Backend/
    |-- Edge.cs, Graph.cs       <- grafo dirigido con lista de adyacencia
    |-- City.cs                 <- el grafo y el conteo de calles
    |-- CityFile.cs             <- carga y valida city.txt
    |-- Package.cs, Stop.cs     <- paquete (recogida/entrega) y parada
    |-- PackageFile.cs          <- carga y valida packages.txt
    |-- InputValidator.cs       <- valida posición inicial y alcanzabilidad
    |-- ShortestPaths.cs        <- Dijkstra con PriorityQueue y reconstrucción del camino
    |-- RoutePlanner.cs         <- heurística de inserción + mejora local
    |-- RoutePrinter.cs         <- arma la salida
    |-- SeededRandom.cs         <- generador con semilla fija
    |-- DataFileException.cs    <- errores de los archivos de entrada
```

## Estrategia

**1. Distancias con Dijkstra.** El mapa es un grafo dirigido: una calle de doble sentido se guarda como dos aristas y una de un solo sentido, como una sola. No hace falta conocer la distancia entre las 100 ubicaciones, solo entre los puntos que importan: la posición inicial y los puntos de recogida y entrega. Por eso se ejecuta Dijkstra una vez desde cada uno de esos puntos, y se guardan la distancia mínima y el camino. Como las calles tienen sentido, la distancia de X a Y puede ser distinta de la de Y a X, y se guardan las dos.

**2. Por qué no se prueban todas las combinaciones.** Con 30 paquetes hay 60 paradas. Aun respetando que la recogida va antes que la entrega, quedan 60! / 2^30 órdenes posibles, un número de 73 cifras. Ningún computador alcanza a revisarlas todas. Es el problema de recogida y entrega, una variante del agente viajero, que no tiene un algoritmo exacto y rápido para tamaños grandes, por lo que se usa una heurística.

**3. Inserción más barata.** Los paquetes se toman en un orden aleatorio y la ruta se construye paquete por paquete. Para cada paquete se prueban todas las posiciones donde caben su recogida y su entrega (la recogida siempre antes que la entrega), y se deja donde menos alarga la ruta.

**4. Mejora local.** Después se saca de la ruta un paquete (su recogida y su entrega) y se vuelve a insertar en su mejor posición. Si la ruta baja, el cambio se conserva. Esto se repite con todos los paquetes hasta que ninguno mejora la ruta.

**5. Reinicios con semilla fija.** El resultado depende del orden aleatorio inicial, así que todo el proceso se repite 300 veces con distintos órdenes y se conserva la mejor ruta. El generador de números aleatorios tiene una semilla fija (7), de modo que el resultado es siempre el mismo en cualquier computador.

**6. Verificación.** Antes de imprimir, `IsValid` comprueba que cada paquete se recoge exactamente una vez y se entrega exactamente una vez, después de recogerlo. El total que se muestra es la suma de los tramos.

**Resultado:** con `city.txt`, `packages.txt` y posición inicial `D`, la ruta mide **30.15 km**. En la tabla de referencia del enunciado, el vecino más cercano da 40.52 km y la inserción con mejoras da 30.38 km.

## Validaciones

Antes de calcular, el programa revisa los archivos y muestra los errores con el número de línea: formato de la línea, distancia que no es un número positivo, sentido distinto de `TwoWay` y `OneWay`, calle repetida (`A,B` y `B,A` son la misma), ubicaciones que no existen en el mapa, acción distinta de `Pickup` y `Delivery`, número de paquete inválido, paquetes con dos recogidas, dos entregas o con una de las dos faltando, y puntos que no se pueden alcanzar respetando el sentido de las calles.

## Salida con city.txt, packages.txt y posición inicial D

```
Posición inicial: D
Paquetes: 30   Ubicaciones: 100   Calles: 142 (30 de un solo sentido)

 1. En D: recoger paquete 18.
 2. Ir de D a BE (620 m): recoger paquete 7.
      Camino: D -> BT -> BE
 3. Ir de BE a X (490 m): recoger paquete 12.
      Camino: BE -> E -> X
 4. Ir de X a BU (560 m): recoger paquetes 8 y 28.
      Camino: X -> B -> BU
 5. Ir de BU a CN (430 m): recoger paquetes 1, 2 y 3.
      Camino: BU -> CN
 6. Ir de CN a AM (780 m): recoger paquete 30.
      Camino: CN -> BU -> AM
 7. Ir de AM a AX (270 m): recoger paquete 17.
      Camino: AM -> AK -> AX
 8. Ir de AX a AQ (170 m): recoger paquete 9.
      Camino: AX -> AQ
 9. Ir de AQ a BS (250 m): recoger paquete 25.
      Camino: AQ -> BS
10. Ir de BS a CH (460 m): recoger paquete 10.
      Camino: BS -> CT -> CJ -> CH
11. Ir de CH a CS (770 m): recoger paquete 19.
      Camino: CH -> CJ -> CT -> BS -> CS
12. Ir de CS a AP (770 m): recoger paquete 5.
      Camino: CS -> AE -> AP
13. Ir de AP a AT (350 m): recoger paquete 27.
      Camino: AP -> AT
14. Ir de AT a BV (1000 m): entregar paquete 19.
      Camino: AT -> AQ -> AX -> F -> BV
15. Ir de BV a AB (470 m): recoger paquete 4.
      Camino: BV -> AB
16. Ir de AB a BW (2360 m): entregar paquete 30.
      Camino: AB -> BV -> F -> AX -> S -> K -> N -> BW
17. Ir de BW a CL (270 m): recoger paquete 14.
      Camino: BW -> CL
18. Ir de CL a R (360 m): recoger paquetes 6 y 21.
      Camino: CL -> R
19. Ir de R a BN (810 m): entregar paquete 7.
      Camino: R -> CL -> BN
20. Ir de BN a AO (1300 m): entregar paquete 3 y recoger paquete 11.
      Camino: BN -> Y -> AV -> CG -> AI -> AO
21. Ir de AO a AI (170 m): recoger paquete 24.
      Camino: AO -> AI
22. Ir de AI a BM (550 m): entregar paquetes 2 y 10.
      Camino: AI -> AS -> BM
23. Ir de BM a BI (1750 m): recoger paquete 13.
      Camino: BM -> AS -> BH -> BL -> CO -> BI
24. Ir de BI a Q (1380 m): recoger paquetes 22 y 29.
      Camino: BI -> CO -> AZ -> V -> O -> BY -> Q
25. Ir de Q a AA (1450 m): entregar paquete 12.
      Camino: Q -> BJ -> CI -> Z -> AA
26. Ir de AA a CP (1030 m): entregar paquete 9.
      Camino: AA -> Z -> CA -> BT -> CP
27. Ir de CP a AD (670 m): entregar paquetes 5 y 13.
      Camino: CP -> BT -> P -> CB -> AD
28. Ir de AD a AR (280 m): entregar paquete 8 y recoger paquete 20.
      Camino: AD -> AR
29. Ir de AR a BB (150 m): recoger paquete 16.
      Camino: AR -> BB
30. Ir de BB a AJ (400 m): entregar paquete 29 y recoger paquetes 23 y 26.
      Camino: BB -> AJ
31. Ir de AJ a AC (2030 m): entregar paquete 17.
      Camino: AJ -> BB -> AR -> AD -> CB -> P -> BT -> D -> AC
32. Ir de AC a CD (130 m): entregar paquete 25.
      Camino: AC -> CD
33. Ir de CD a BY (810 m): entregar paquete 16.
      Camino: CD -> BA -> BG -> BY
34. Ir de BY a BF (1170 m): entregar paquetes 18 y 23.
      Camino: BY -> O -> I -> BG -> BA -> AG -> BF
35. Ir de BF a BE (710 m): entregar paquete 21.
      Camino: BF -> X -> E -> BE
36. Ir de BE a T (440 m): entregar paquetes 24 y 27.
      Camino: BE -> T
37. Ir de T a CV (820 m): entregar paquete 28.
      Camino: T -> CF -> W -> CV
38. Ir de CV a CU (540 m): recoger paquete 15.
      Camino: CV -> BX -> CU
39. Ir de CU a M (1060 m): entregar paquete 1.
      Camino: CU -> CV -> W -> CM -> M
40. Ir de M a AE (430 m): entregar paquete 26.
      Camino: M -> CM -> AE
41. Ir de AE a AP (370 m): entregar paquetes 11 y 22.
      Camino: AE -> AP
42. Ir de AP a AT (350 m): entregar paquetes 14 y 15.
      Camino: AP -> AT
43. Ir de AT a AQ (200 m): entregar paquete 6.
      Camino: AT -> AQ
44. Ir de AQ a CT (350 m): entregar paquete 4.
      Camino: AQ -> BS -> CT
45. Ir de CT a CR (420 m): entregar paquete 20.
      Camino: CT -> CR

Todos los paquetes fueron recogidos y entregados.
Recorrido total: 30.15 km
```

## Salida del ejemplo pequeño (city_mini.txt, packages_mini.txt, posición inicial A)

```
Posición inicial: A
Paquetes: 3   Ubicaciones: 7   Calles: 7 (1 de un solo sentido)

 1. Ir de A a C (400 m): recoger paquete 1.
      Camino: A -> B -> C
 2. Ir de C a E (350 m): recoger paquete 2.
      Camino: C -> B -> E
 3. Ir de E a G (270 m): entregar paquete 1 y recoger paquete 3.
      Camino: E -> F -> G
 4. Ir de G a A (820 m): entregar paquete 3.
      Camino: G -> F -> E -> B -> A
 5. Ir de A a D (600 m): entregar paquete 2.
      Camino: A -> B -> C -> D

Todos los paquetes fueron recogidos y entregados.
Recorrido total: 2.44 km
```

La ruta del ejemplo pequeño mide 2.44 km, igual que la óptima del enunciado. El orden de las paradas es distinto, pero con la misma distancia total.