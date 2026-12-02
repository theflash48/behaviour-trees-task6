# Actividad 6 · Museum Heist Extension

Abre el proyecto con **Unity 6000.3.16f1**. La escena de la práctica es `Assets/BTree.unity`. Pulsa **Play** y selecciona un caso en la barra inferior o con las teclas **1–4**.

| Caso | Resultado esperado |
| --- | --- |
| **1 · Gema** | Con las dos piezas disponibles, el ladrón recoge la gema y escapa a la furgoneta. |
| **2 · Mona Lisa** | Con la gema ausente, el ladrón recoge la Mona Lisa y escapa. |
| **3 · Alarma en marcha** | La alarma salta durante el trayecto. El ladrón abandona el robo, llega a la furgoneta y deja las dos piezas en su sitio. |
| **4 · Sin piezas** | El ladrón patrulla los cuatro puntos y repite la ronda. |

**Espacio** activa la alarma manualmente. **R** vuelve a empezar el caso actual. El panel superior muestra la rama en curso, el botín y la alarma.

## Árbol de comportamiento

```text
Museum Heist
└── Ladrón [PrioritySelector]
    ├── Escapar [Sequence, 100]
    │   ├── ¿Hay que escapar? [Selector]
    │   │   ├── ¿Tiene botín? [Condition]
    │   │   └── ¿Alarma activa? [Condition]
    │   ├── Ir a la furgoneta [MoveToTarget]
    │   └── Salir del museo [ActionStrategy]
    ├── Robar [UntilFail, 50]
    │   └── Elegir pieza [Selector]
    │       ├── Robar gema [Sequence: disponible, acercarse, recoger]
    │       └── Robar Mona Lisa [Sequence: disponible, acercarse, recoger]
    └── Patrullar [PatrolStrategy, 10]
```

El selector raíz comprueba primero si debe escapar en cada tick. Cuando aparece la alarma durante un robo, la rama de escape da al `NavMeshAgent` un destino nuevo y se reinicia la rama interrumpida. El movimiento devuelve `Running` hasta que el agente llega o `Failure` si la pieza desaparece o la ruta no es válida. Recoger una pieza devuelve `Success` y registra el botín. El decorador mantiene el árbol activo tras ese éxito para que el selector de prioridades pueda iniciar la huida en el siguiente tick.

El proyecto amplía el [ejemplo de clase](https://github.com/jjorgeProjects/BehaviourTrees) y conserva su licencia Apache 2.0.
