

Generador de partículas hecho 100% por código aplicando las matemáticas del tiro parabólico, sin depender de físicas automáticas. Al pulsar el espacio, el sistema genera una ráfaga de esferas. Cada una sale con velocidad, ángulo y tiempo de vida aleatorios para que la explosión quede natural y no parezca predeterminada.
===

# 

# El cálculo está adaptado a 3D: traza el arco de caída por la gravedad, pero repartiendo el movimiento en 360 grados para que salten en todas direcciones como una fuente. El propio generador va actualizando las posiciones constantemente y se encarga de destruir las partículas cuando "se quedan sin tiempo" para limpiar la memoria y evitar "crasheos".

# 



