using UnityEngine;
using System.Collections.Generic;
using Asfixia.Core.Domain;

namespace Asfixia.Unity
{
    public class AgentRenderer : MonoBehaviour
    {
        [Header("Materials")]
        public Material playerMaterial;
        public Material pawnMaterial;
        public Material knightMaterial;
        public Material bishopMaterial;
        public Material queenMaterial;

        private Dictionary<int, GameObject> _agentObjects = new();

        public void Initialize(List<Agent> agents, int playerAgentId)
        {
            foreach (var agent in agents)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                go.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
                go.transform.position = GridHelper.GridToWorld(agent.X, agent.Y) + Vector3.up * 0.35f;
                go.transform.parent = transform;
                go.name = agent.Type switch
                {
                    AgentType.Player => "Player",
                    AgentType.Knight => $"Knight_{agent.Id}",
                    AgentType.Bishop => $"Bishop_{agent.Id}",
                    AgentType.Queen  => $"Queen_{agent.Id}",
                    _                => $"Pawn_{agent.Id}"
                };

                go.GetComponent<Renderer>().material = SelectMaterial(agent);
                _agentObjects[agent.Id] = go;
            }
        }

        public void Refresh(List<Agent> agents)
        {
            foreach (var agent in agents)
            {
                if (_agentObjects.TryGetValue(agent.Id, out var go))
                    go.transform.position = GridHelper.GridToWorld(agent.X, agent.Y) + Vector3.up * 0.35f;
            }
        }

        private Material SelectMaterial(Agent agent)
        {
            return agent.Type switch
            {
                AgentType.Player => playerMaterial,
                AgentType.Knight => knightMaterial,
                AgentType.Bishop => bishopMaterial,
                AgentType.Queen  => queenMaterial,
                _                => pawnMaterial
            };
        }
    }
}
