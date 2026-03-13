# Instructions
Make a chain of dominoes.

Compute a way to order a given set of domino stones so that they form a correct domino chain. In the chain, the dots on one half of a stone must match the dots on the neighboring half of an adjacent stone. Additionally, the dots on the halves of the stones without neighbors (the first and last stone) must match each other.

For example given the stones [2|1], [2|3] and [1|3] you should compute something like [1|2] [2|3] [3|1] or [3|2] [2|1] [1|3] or [1|3] [3|2] [2|1] etc, where the first and last numbers are the same.

For stones [1|2], [4|1] and [2|3] the resulting chain is not valid: [4|1] [1|2] [2|3]'s first and last numbers are not the same. 4 != 3

Some test cases may use duplicate stones in a chain solution, assume that multiple Domino sets are being used.

---


---

flowchart TD
    %% --- CONTROL PRINCIPAL ---
    A([Inicio]) --> B{¿Hay fichas?}
    B -- No --> C["[Devolver cadena vacía]"]
    B -- Sí --> D["Iterar fichas como inicio (i)"]
    D --> E[Limpiar 'chain' y 'used']
    E --> F["Agregar ficha i a 'chain' y used[i]=true"]
    F --> G{Backtrack}
    G -- Éxito --> H["[Devolver 'chain']"]
    G -- Falla --> I{¿Quedan inicios por probar?}
    I -- Sí --> D
    I -- No --> J["[Devolver vacío (sin solución)]"]

    %% --- PROCEDIMIENTO BACKTRACK ---
    subgraph BACKTRACK
        direction TB
        BT0{¿chain.Count == total?}
        BT0 -- Sí --> BT1{¿Último.derecha == Primero.izquierda?}
        BT1 -- Sí --> BTOK["[Éxito]"]
        BT1 -- No --> BTF["[Falla]"]

        BT0 -- No --> BT2[need = Último.derecha]
        BT2 --> BT3{Iterar fichas no usadas}

        BT3 -- Encaja normal (a == need) --> N1["Agregar (a,b) a 'chain' y used=true"]
        N1 --> N2{Backtrack}
        N2 -- Éxito --> BTOK
        N2 -- Falla --> N3[Quitar última y used=false] --> BT3

        BT3 -- Encaja invertida (b == need) --> F1["Agregar (b,a) a 'chain' y used=true"]
        F1 --> F2{Backtrack}
        F2 -- Éxito --> BTOK
        F2 -- Falla --> F3[Quitar última y used=false] --> BT3

        BT3 -- Ninguna encaja --> BTF
    end

    %% Conexiones entre el bloque principal y el subproceso Backtrack
    G --> BT0
    BTOK --> H
    BTF --> G