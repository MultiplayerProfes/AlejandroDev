# 🏆 Guía de Misión (Parte 2): Modo de Juego por Rondas, K/D, TAB y Respawn

¡Felicidades por lograr el multijugador! Ahora vamos a convertir tu proyecto en un **Shooter PvP por Rondas** completo con:
* **Tiempo por ronda** y **tiempo general de partida**.
* **Combate entre jugadores (PvP)** con barra de vida y **Respawn** automático.
* **Muerte por caída al vacío** (si te caes del mapa, mueres y reapareces).
* **Tabla de Puntajes (`TAB`)** con Nombre, Kills, Deaths, K/D y Ping en milisegundos.
* **Ganador de Ronda**: al llegar el reloj a `00:00`, muestra al ganador durante unos segundos y todos comienzan la siguiente ronda desde `0`.

```mermaid
graph LR
    A[Misión 5: Arreglar Disparos y Dianas] --> B[Misión 6: Vida PvP, Caídas y Respawn]
    B --> C[Misión 7: Rondas, Reloj y Tabla con TAB]
    C --> D[Misión 8: Puntos de Spawn en el Mapa]
```

---

## 🔧 Misión 5: ¿Por qué no se rompían las dianas? (Corrección de `Weapon.cs`)

Antes de activar el combate entre jugadores, asegúrate de tener la versión actualizada de `Weapon.cs` y revisa estos 3 puntos en tus dianas (`Target_Dummy`):

### ¿Qué se corrigió en `Weapon.cs`?
1. **Cámara propia en multijugador**: Antes buscaba `Camera.main`, lo que en multijugador podía tomar la cámara de otro jugador. Ahora busca primero la cámara dentro de tu propio `Player`.
2. **Ignorar tu propio cuerpo/arma**: Si el cubo que simula la pistola tenía un `Box Collider` puesto, el rayo láser chocaba primero contra tu propia pistola y nunca llegaba a la diana. Ahora el disparo ignora cualquier collider que pertenezca a tu propio jugador.
3. **Buscar `IDamageable` en el padre**: Funciona tanto si disparas a un objeto simple como a una diana o jugador con piezas hijas.

### Checklist rápida para tus dianas (`Target_Dummy`)
1. Selecciona cada diana en la escena y verifica que tenga:
   * Un **Collider** (ej. `Box Collider`) con **Is Trigger DESACTIVADO**.
   * `NetworkObject`
   * `NetworkTarget` (y que hayas **quitado** el viejo `Target.cs` de un jugador).
2. En el cubo que usas como **pistola** dentro de la `Main Camera` del Prefab `Player`, es buena práctica **quitarle el `Box Collider`** (clic derecho ➔ *Remove Component*) para que no estorbe físicamente al caminar.
3. **Guarda la escena (`Ctrl + S`)** antes de probar.

---

## ❤️ Misión 6: Vida PvP, Muerte por Caída y Respawn (`NetworkPlayerHealth.cs`)

Ahora los jugadores podrán dispararse entre sí, morir si su vida llega a `0` o si se caen del escenario, y reaparecer automáticamente después de unos segundos.

### Pasos en Unity
1. Abre tu Prefab **`Player`** (en `Assets/Prefab/`).
2. Haz clic en **Add Component** y agrega **`NetworkPlayerHealth`**.
3. En el Inspector de `NetworkPlayerHealth`, puedes ajustar:
   * **Max Health**: `100` (con daño `25`, necesitas 4 disparos para eliminar a un rival).
   * **Respawn Delay**: `3` (segundos antes de reaparecer).
   * **Fall Death Y**: `-10` (si el jugador cae por debajo de `Y = -10`, muere y reaparece automáticamente).
4. Asegúrate de que el `Player` también tenga la versión actualizada de **`PlayerMovement.cs`** (para reiniciar la velocidad de caída al reaparecer) y **`NetworkPlayerSetup.cs`**.
5. Guarda los cambios (`Ctrl + S`).

### 🎮 ¡Pruébalo!
* Conéctate con 2 jugadores y dispara a tu compañero: verás que parpadea en rojo, baja su vida abajo a la derecha (`❤ VIDA: 100 / 100`) y al llegar a `0` desaparece, sale el anuncio en el **Kill Feed** y reaparece a los 3 segundos.
* Camina hacia el borde del suelo y déjate caer: al bajar de `Y = -10`, aparecerá el mensaje en el chat (`💀 TuNombre cayó al vacío`) y reaparecerás arriba.

---

## ⏱️ Misión 7: Modo por Rondas, Ganador y Tabla K/D con `TAB` (`NetworkGameManager.cs`)

Vamos a agregar el cerebro de la partida que controla el reloj de cada ronda, el tiempo total, el ganador, el reinicio a `0` y el marcador con `TAB`.

### Pasos en Unity
1. En **Hierarchy**, clic derecho ➔ **Create Empty** y llámalo **`GameManager`**.
2. Selecciona `GameManager` y agrégale estos dos componentes:
   * **`NetworkObject`**
   * **`NetworkGameManager`**
3. En el Inspector de `NetworkGameManager`, configura a tu gusto:
   * **Round Duration**: `90` segundos (puedes poner `30` para probar el cambio de ronda rápido).
   * **Intermission Duration**: `6` segundos (tiempo que se muestra el ganador antes de empezar la siguiente ronda).
   * **Scoreboard Key**: `Tab`.
4. **Guarda la escena (`Ctrl + S`)**.

### ¿Qué verás en pantalla al jugar?
* **Arriba en el centro**: Número de ronda, cuenta regresiva de la ronda actual y tiempo general total de la partida.
* **Manteniendo presionada la tecla `TAB`**: Se abre la tabla con todos los jugadores ordenados del 1.º al último mostrando:
  * **Jugador** (tu nombre)
  * **Kills** (veces que eliminaste rivales)
  * **Deaths** (veces que te eliminaron o caíste al vacío)
  * **K/D** (relación Kills / Deaths)
  * **Ping** (latencia en `ms`)
* **Al terminar el tiempo de la ronda (`00:00`)**:
  * Aparece el cartel con el **Ganador de la Ronda** y la tabla final durante unos segundos.
  * Al terminar la cuenta regresiva, inicia automáticamente la **siguiente ronda**, todos los puntajes vuelven a **`0`** y todos reaparecen en sus puntos de inicio con la vida llena.

---

## 📍 Misión 8 (Opcional): Crear Puntos de Spawn en tu Mapa

Por defecto, `NetworkGameManager` reparte a los jugadores en círculo en el centro del mapa. Si quieres elegir **exactamente dónde aparecen** (por ejemplo, en las 4 esquinas de tu arena):

1. En **Hierarchy**, crea 4 objetos vacíos (`Create Empty`): `Spawn_1`, `Spawn_2`, `Spawn_3`, `Spawn_4`.
2. Muévelos a distintas zonas seguras de tu mapa (a altura `Y = 1.5` para que no queden metidos en el suelo).
3. Selecciona `GameManager` en la Hierarchy.
4. En `NetworkGameManager`, despliega **Spawn Points**, pon el tamaño en `4` y arrastra `Spawn_1`, `Spawn_2`, `Spawn_3` y `Spawn_4`.
5. Guarda con `Ctrl + S`.

---

## 🏆 Retos Extra

- [ ] **Arena con peligro real**: Haz plataformas separadas con huecos entre ellas para que los jugadores puedan empujarse o caer al vacío (`Fall Death Y = -5`).
- [ ] **Rondas relámpago**: Prueba configurar `Round Duration = 45` y `Max Health = 50` para partidas súper rápidas.
- [ ] **Mejor arma**: Experimenta cambiando `fireRate` y `damage` en `Weapon.cs` para crear un rifle rápido o un francotirador de 1 disparo (`damage = 100`, `fireRate = 0.8`).
