using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace camegone.StrangeAttractors {
    public class LorenzAttractor : UdonSharpBehaviour
    {
        // properties on the inspector
        [SerializeField] private float _ParameterBeta = 8f / 3f;
        [SerializeField] private float _ParameterRho = 28f;
        [SerializeField] private float _ParameterSigma = 10f;
        [SerializeField] private GameObject _ParticleUnit;
        [SerializeField] private int _ParticleCount = 20;
        [SerializeField] private float _ReleaseIntervalSecs = 0.4f;
        

        private GameObject[] _particles;
        private int _releasedParticles = 0;
        private int _releaseTimer = 0;
        private int _ReleaseIntervalTicks = 0;

        private Vector3 _lastPosition;
        private bool _active = false;
        private float _timer = 0.0f;

        // variables for queue
        int _head = 0;
        private Vector3[] _positions;
        private int _posBufLen;

        private void StartUp()
        {
            _posBufLen = _ParticleCount*_ReleaseIntervalTicks;
            _particles = new GameObject[_ParticleCount];
            _positions = new Vector3[_posBufLen];

            // make clones of the particle
            for (var i = 0; i < _ParticleCount; i += 1)
                _particles[i] = Instantiate(_ParticleUnit, this.gameObject.transform);
            // initialize positions buffer
            for (var i = 0; i < _posBufLen; i += 1)
                _positions[i] = _ParticleUnit.transform.localPosition;
            _lastPosition = _ParticleUnit.transform.localPosition;

            // hide the original particle
            _ParticleUnit.SetActive(false);
            // initialize calculations
            _releasedParticles = 1;
            _active = true;
        }

        public void FixedUpdate()
        {
            // get update rate then start up
            if (!_active) {
                _ReleaseIntervalTicks = (int) (_ReleaseIntervalSecs / Time.deltaTime);
                StartUp();
                return;
            }
            
            _releaseTimer += 1;
            if (_releaseTimer >= _ReleaseIntervalTicks)
            {
                if (_releasedParticles < _ParticleCount)
                    _releasedParticles += 1;
                _releaseTimer = 0;
            }

            // calculate the position of the head of the particles
            // _lastPosition = SolveEuler(_lastPosition, Time.deltaTime);
            float dx = _ParameterSigma * (_lastPosition.y - _lastPosition.x);
            float dy = _lastPosition.x * (_ParameterRho - _lastPosition.z) - _lastPosition.y;
            float dz = _lastPosition.x * _lastPosition.y - (_ParameterBeta) * _lastPosition.z;

            _lastPosition = new Vector3(
                _lastPosition.x + (dx * Time.deltaTime),
                _lastPosition.y + (dy * Time.deltaTime),
                _lastPosition.z + (dz * Time.deltaTime)
            );

            _positions[_head] = _lastPosition;
            // move each released particle
            for (var i = 0; i < _releasedParticles; i++)
            {
                int c = _head - i * _ReleaseIntervalTicks;
                c = (c < 0) ? c + _posBufLen: c;
                _particles[i].transform.localPosition = _positions[c];
            }
            // loop the buffer index
            _head = (_head + 1) % _posBufLen;
        }

        /*
        // Integrate the variables by Euler method
        private Vector3 SolveEuler(Vector3 pos, float dt)
        {
            // pos := Vector3(px, py, pz)
            // deriv := Vector3(dx/dt, dy/dt, dz/dt)
            Vector3 deriv = LorenzEquation(pos);
            // return Vector3(px + dx, py + dy, pz + dz)
            return new Vector3(
                pos.x + (deriv.x * dt),
                pos.y + (deriv.y * dt),
                pos.z + (deriv.z * dt)
            );
        }

        private Vector3 LorenzEquation(Vector3 pos) {
            // return Vector3(dx/dt, dy/dt, dz/dt)
            return new Vector3(
                _ParameterSigma * (pos.y - pos.x),
                pos.x * (_ParameterRho - pos.z) - pos.y,
                pos.x * pos.y - (_ParameterBeta) * pos.z
            );
        }
        */
    }
}