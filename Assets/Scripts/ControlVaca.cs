using UnityEngine;

public class ControlVaca : MonoBehaviour
{

    // --- VARIABLES DE COLOR DE ESTADO ---
    public Color colorPastando = Color.green;    // Verde
    public Color colorCaminando = Color.yellow;  // Amarillo
    public Color colorAsustada = Color.red;      // Rojo

    // Referencia privada al componente de renderizado (para cambiar el color)
    private MeshRenderer meshRenderer;

    // Función pública para reactivar el movimiento
    public void ActivarMovimiento()
    {
        // 1. Reactivar el movimiento
        estaMoviendose = true;

        // 2. Asegurarse de que no esté atascada en el estado de pastoreo
        estaPastando = false;

        // 3. Resetear el tiempo de giro/pastoreo con nueva aleatoriedad
        float retraso = Random.Range(0f, intervaloGiro);
        proximoGiroTiempo = Time.time + intervaloGiro + retraso;
    }
    private void ActualizarColorVaca()
    {
        if (meshRenderer == null) return;

        if (enHuida)
        {
            meshRenderer.material.color = colorAsustada;
        }
        else if (estaPastando)
        {
            meshRenderer.material.color = colorPastando;
        }
        else
        {
            meshRenderer.material.color = colorCaminando;
        }
    }
    // NUEVA FUNCIÓN: Llamada por ShipControl para iniciar la espera del impacto
    public void EsperarAterrizajeYCaida()
    {
        // Solo activamos la bandera de espera.
        esperandoAterrizaje = true;
    }

    // Parámetros públicos para ajustar el movimiento en el Inspector
    public float velocidadAvance = 2.0f; // Velocidad de movimiento hacia adelante
    public float velocidadGiro = 100.0f; // Velocidad para girar cuando cambia de dirección
    public float intervaloGiro = 3.0f; // Tiempo que espera antes de decidir girar

    // --- VARIABLES DE MIEDO ---
    public float velocidadHuida = 5.0f; // Velocidad temporal al caer
    public float duracionHuida = 1.0f; // Cuánto tiempo dura el estado de miedo
    private float finHuidaTiempo; // Cuándo termina el miedo
    private bool enHuida = false; // Bandera de estado
    private bool esperandoAterrizaje = false; // NUEVA: Bandera para esperar la caída

    // --- VARIABLES DE PASTAR ---

    private bool estaPastando = false;

    private float proximoGiroTiempo; // Tiempo en el juego para el próximo giro
    private bool estaMoviendose = true; // Control para que no se mueva al ser abducida

    // Esta función se llama una vez al inicio
    void Start()
    {
        // Obtener el componente MeshRenderer (el que dibuja la vaca)
        meshRenderer = GetComponent<MeshRenderer>(); // <-- PEGAR ESTA LÍNEA

        // 1. ROTACIÓN INICIAL ALEATORIA
        float rotacionAleatoria = Random.Range(0f, 360f);
        transform.Rotate(Vector3.up, rotacionAleatoria);

        // 2. RETRASO INICIAL ALEATORIO
        // Sumamos un pequeño tiempo aleatorio para que los eventos de giro no coincidan
        float retraso = Random.Range(0f, intervaloGiro);

        // Inicializar el tiempo para el primer giro usando el retraso
        proximoGiroTiempo = Time.time + intervaloGiro + retraso;

        // 3. --- ASIGNAR EL COLOR INICIAL ---
        ActualizarColorVaca();
        // ------------------------------------------
    }

    // Update se llama una vez por frame
    void Update()
    {
        if (estaMoviendose)
        {
            // 1. DETERMINAR VELOCIDAD Y ESTADO
            float velocidadActual = velocidadAvance;
            bool movimientoBloqueadoPorPastar = estaPastando;

            // LÓGICA DE HUÍDA: SI estamos en Huida, usamos velocidad rápida y ANULAMOS el pastoreo.
            if (enHuida)
            {
                velocidadActual = velocidadHuida; // Usar la velocidad rápida
                movimientoBloqueadoPorPastar = false; // El miedo anula el pastoreo

                // Comprobar si el tiempo de miedo terminó
                if (Time.time >= finHuidaTiempo)
                {
                    enHuida = false; // El miedo termina
                    ActualizarColorVaca();
                }
            }

            // 2. MOVIMIENTO
            // Moverse si NO está pastando (movimientoBloqueadoPorPastar == false)
            if (!movimientoBloqueadoPorPastar)
            {
                // Mover hacia adelante con la velocidad determinada (normal, o huida si enHuida es true)
                transform.Translate(Vector3.forward * velocidadActual * Time.deltaTime);
            }

            // 3. CONTROLAR GIRO/PASTEO (Solo si no estamos huyendo)
            if (!enHuida && Time.time >= proximoGiroTiempo)
            {
                // (Tu lógica de pastoreo existente, que no se ejecuta durante la huida)
                estaPastando = !estaPastando;

                ActualizarColorVaca();

                if (estaPastando)
                {
                    // Si va a Pastar: (Se detiene)
                    float tiempoPastando = Random.Range(intervaloGiro * 2f, intervaloGiro * 4f);
                    proximoGiroTiempo = Time.time + tiempoPastando;
                }
                else
                {
                    // Si va a Moverse: (Gira y camina)
                    float anguloGiro = Random.Range(-90f, 90f);
                    transform.Rotate(Vector3.up, anguloGiro);
                    proximoGiroTiempo = Time.time + intervaloGiro;
                }
            }
        }
    }

    // Función pública para desactivar el movimiento (será llamada por ShipControl)
    public void DesactivarMovimiento()
    {
        estaMoviendose = false;
        // Opcional: Asegurarse de que el Rigidbody no se vea afectado por las rotaciones de transform.Translate
        // Rigidbody vacaRb = GetComponent<Rigidbody>();
        // if (vacaRb != null) vacaRb.isKinematic = true;
    }
    void OnCollisionEnter(Collision collision)
    {
        // Solo actuamos si la vaca estaba inmóvil Y la nave nos dijo que esperáramos el aterrizaje.
        if (!estaMoviendose && esperandoAterrizaje)
        {
            // 1. Desactivar la espera (ya aterrizamos)
            esperandoAterrizaje = false;

            // 2. Reactiva el pastoreo
            ActivarMovimiento();

            // 3. INICIA EL ESTADO DE PÁNICO
            enHuida = true; // <-- ESTADO ROJO ACTIVO
            finHuidaTiempo = Time.time + duracionHuida;

            // --- CAMBIO DE COLOR (MOVIDO AQUÍ) ---
            ActualizarColorVaca(); // <-- LLAMAR AHORA: Con 'enHuida' en true, el color será ROJO.
                                   // ------------------------------------

            // Gira rápidamente en una dirección aleatoria para simular pánico
            float anguloHuida = Random.Range(-180f, 180f);
            transform.Rotate(Vector3.up, anguloHuida);

            Debug.Log("Vaca ha aterrizado, entra en pánico y reanuda el pastoreo.");
        }
    }
}
