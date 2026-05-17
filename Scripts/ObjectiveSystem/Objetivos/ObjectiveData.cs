using UnityEngine;
using UnityEngine.Events;
using MidnightMorgue.Core;

namespace MidnightMorgue.Objectives
{
    /// <summary>
    /// Datos de un objetivo. Arrastrá uno al ObjectiveSystem por cada
    /// paso del flujo de la demo.
    ///
    /// nextStage = None deja el stage sin cambiar al completar.
    /// </summary>
    [CreateAssetMenu(fileName = "NewObjective", menuName = "MidnightMorgue/ObjectiveData")]
    public class ObjectiveData : ScriptableObject
    {
        [Header("Identificación")]
        public string ObjectiveID;          // "autopsy_1", "find_flashlight", etc.

        [Header("UI")]
        [TextArea(1, 3)]
        public string Description;          // Texto que ve el jugador

        [Header("Stage al completar")]
        [Tooltip("GameStage al que avanza el mundo cuando se completa este objetivo.\n" +
                 "Dejá en Normal si este objetivo no cambia el stage.")]
        public GameStage NextStage = GameStage.Normal;

        [Header("¿Avanza el stage?")]
        [Tooltip("Si está desmarcado, el objetivo se completa pero no toca el stage.")]
        public bool AdvancesStage = true;
    }
}