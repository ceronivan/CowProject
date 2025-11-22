using UnityEngine;

public class ShipControl : MonoBehaviour
{
    public float velocidadMovimiento = 10.0f;
    public float alturaNave = 5.0f; // Altura a la que la nave se mantendrá

    // --- VARIABLES DE ABDUCCIÓN ---
    public Light luzAbduccion; // Referencia a la Spot Light que creamos

    public string botonAbduccion = "Fire1"; // Botón para abducir CTRL IZQ
    public float velocidadAbduccion = 5.0f;     // Qué tan rápido sube la vaca
    public float alturaMaximaAbduccion = 5.0f;  // Altura para destruir/recolectar

    private bool abduciendo = false;            // Bandera para saber si estamos en proceso
    private Transform vacaAbducida;             // Referencia al Transform de la vaca

    // La vaca que estamos detectando, pero que no estamos necesariamente abduciendo aún
    private Transform vacaDetectada;

    // Update se llama una vez por frame
    void Update()
    {// -------------------------------------------------------------
     // A. MOVIMIENTO HORIZONTAL Y ALTURA FIJA
     // -------------------------------------------------------------

        // Movimiento Horizontal
        float movimientoHorizontal = Input.GetAxis("Horizontal"); // A/D
        float movimientoVertical = Input.GetAxis("Vertical");   // W/S

        Vector3 direccionMovimiento = new Vector3(movimientoHorizontal, 0, movimientoVertical);

        // Aplicar el movimiento
        transform.Translate(direccionMovimiento * velocidadMovimiento * Time.deltaTime, Space.World);

        // Mantenemos la nave a una altura fija (Y)
        Vector3 posicionActual = transform.position;
        transform.position = new Vector3(posicionActual.x, alturaNave, posicionActual.z);


        // -------------------------------------------------------------
        // B. LÓGICA DE ABDUCCIÓN UNIFICADA (PRESIONAR/SOLTAR)
        // -------------------------------------------------------------

        // --- INICIO y ASCENSO ---
        // Esta condición es la NUEVA LÓGICA DE INICIO y ASCENSO.
        // Solo se activa si hay una vaca detectable Y el jugador MANTIENE el botón presionado.
        if (vacaDetectada != null && Input.GetButton(botonAbduccion))
        {
            // LÓGICA DE INICIO (Se ejecuta SOLO la primera vez que se cumple la condición)
            if (!abduciendo)
            {
                abduciendo = true;
                vacaAbducida = vacaDetectada;

                // --- PREPARACIÓN DE LA VACA ---
                ControlVaca controlVaca = vacaAbducida.GetComponent<ControlVaca>();
                if (controlVaca != null) controlVaca.DesactivarMovimiento();

                Rigidbody vacaRb = vacaAbducida.GetComponent<Rigidbody>();
                if (vacaRb != null) vacaRb.isKinematic = true; // CONGELAR VACA

                // Encender la luz
                if (luzAbduccion != null) luzAbduccion.enabled = true;
            }

            // LÓGICA DE ASCENSO (Se ejecuta CADA FRAME mientras el botón está presionado)
            if (abduciendo && vacaAbducida != null)
            {
                // 1. Mover la vaca hacia arriba
                vacaAbducida.Translate(Vector3.up * velocidadAbduccion * Time.deltaTime, Space.World);

                // 2. Comprobar recolección
                if (vacaAbducida.position.y >= alturaNave + alturaMaximaAbduccion)
                {
                    // Destruir, Apagar luz y Reiniciar estado
                    Destroy(vacaAbducida.gameObject);

                    if (luzAbduccion != null) luzAbduccion.enabled = false;

                    abduciendo = false;
                    vacaAbducida = null;
                    vacaDetectada = null;

                    Debug.Log("¡Vaca abducida con éxito!");
                }
            }
        }
        // --- CANCELACIÓN Y CAÍDA ---
        else if (abduciendo)
        {
            // Desactivar Luz
            if (luzAbduccion != null) luzAbduccion.enabled = false;

            // HABILITAR LA FÍSICA Y LA CAÍDA
            Rigidbody vacaRb = vacaAbducida.GetComponent<Rigidbody>();
            if (vacaRb != null) vacaRb.isKinematic = false;

            // OBTENER EL SCRIPT DE LA VACA
            ControlVaca controlVaca = vacaAbducida.GetComponent<ControlVaca>();
            if (controlVaca != null)
            {
                // LLAMAR NUEVA FUNCIÓN: Le dice a la vaca que inicie la cuenta atrás de espera
                controlVaca.EsperarAterrizajeYCaida();
            }

            // Reiniciar Estado de la nave
            abduciendo = false;
            vacaAbducida = null;
            vacaDetectada = null;

            Debug.Log("Abducción cancelada. Botón soltado o nave se alejó.");
        }

        // -------------------------------------------------------------
        // C. MOVIMIENTO DE ABDUCCIÓN (Ascenso)
        // -------------------------------------------------------------

        if (abduciendo && vacaAbducida != null)
        {
            // 1. Mover la vaca hacia arriba
            vacaAbducida.Translate(Vector3.up * velocidadAbduccion * Time.deltaTime, Space.World);

            // 2. Comprobar recolección
            if (vacaAbducida.position.y >= alturaNave + alturaMaximaAbduccion)
            {
                // La destruimos o la movemos a un "inventario"
                Destroy(vacaAbducida.gameObject);

                if (luzAbduccion != null)
                {
                    luzAbduccion.enabled = false;
                }
                // Reiniciar estado
                abduciendo = false;
                vacaAbducida = null;
                vacaDetectada = null; // También limpiamos la detección

                Debug.Log("¡Vaca abducida con éxito!");
            }
        }
    }
    // Función que detecta cuando entramos en el área de una vaca
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("OnTriggerEnter activado. Objeto tocado: " + other.gameObject.name);

        // Solo si es una vaca y no estamos en medio de una abducción
        if (other.gameObject.CompareTag("Vaca") && !abduciendo)
        {
            // Referenciamos la vaca para que el Update sepa que puede abducir
            vacaDetectada = other.transform;
            Debug.Log("Vaca detectada. Presione " + botonAbduccion + " para abducir.");
        }
    }

    // Función que detecta cuando salimos del área de una vaca
    private void OnTriggerExit(Collider other)
    {
        Debug.Log("OnTriggerExit activado. Objeto que salió: " + other.gameObject.name);
        if (other.gameObject.CompareTag("Vaca"))
        {
            // Si salimos del área y estábamos abduciendo, cancelamos el proceso.
            if (abduciendo)
            {
                abduciendo = false;
                vacaAbducida = null;
                Debug.Log("Abducción cancelada. La nave se alejó.");
            }

            // Limpiamos la referencia, no hay vaca bajo la nave
            vacaDetectada = null;
        }
    }
}



