using UnityEngine;

namespace ScrewPuzzle
{
    public interface IClickableObject
    {
        public void OnObjectClicked(Vector3 clickPosition);

        public Vector3 Position { get; }
    }
}