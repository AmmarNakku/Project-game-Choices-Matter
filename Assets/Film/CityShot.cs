using UnityEngine;

namespace PosJaga
{
    public sealed class CityShot : MonoBehaviour
    {
        public bool streetView;
        public Transform detail;
        public FilmActor[] actors;
        public float lateralTravel = .55f;

        public void ShowActors(bool visible)
        {
            foreach (var actor in actors)
                if (actor) actor.gameObject.SetActive(visible);
        }
    }
}
