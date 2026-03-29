using System;
using System.Collections.Generic;
using UnityEngine;

namespace PrimeOut.Core
{
    public sealed class PrimeRunState : MonoBehaviour
    {
        public enum PrimeCollectResult
        {
            Failed,
            ScoredOnly,
            AddedToInventory
        }

        [SerializeField] private PrimeRunConfig config;

        private readonly List<PrimeTarget> _targets = new();
        private readonly PrimeInventory _inventory = new();
        private float _timeRemaining;
        private float _spawnInterval;
        private float _spawnTimer;
        private float _slowEffectTimer;
        private int _score;
        private bool _isGameOver;

        public event Action StateChanged;
        public event Action GameOver;

        public IReadOnlyList<PrimeTarget> Targets => _targets;
        public IReadOnlyList<int> Inventory => _inventory.Primes;
        public float TimeRemaining => _timeRemaining;
        public int Score => _score;
        public bool IsGameOver => _isGameOver;
        public int ActiveLoadoutSize => _inventory.Primes.Count;
        public float PrimeLifetime => config != null ? config.primeLifetime : 5f;
        public float PrimeFadeStartNormalized => config != null ? config.primeFadeStartNormalized : 0.45f;

        private void Awake()
        {
            EnsureConfig();
            ResetRun();
        }

        private void Update()
        {
            if (_isGameOver || config == null)
            {
                return;
            }

            _timeRemaining -= Time.deltaTime;
            if (_timeRemaining <= 0f)
            {
                _timeRemaining = 0f;
                EndRun();
                return;
            }

            float baseSpawnInterval = Mathf.Max(
                config.minimumSpawnInterval,
                _spawnInterval - config.spawnAccelerationPerSecond * Time.deltaTime);
            _spawnInterval = baseSpawnInterval;

            if (_slowEffectTimer > 0f)
            {
                _slowEffectTimer = Mathf.Max(0f, _slowEffectTimer - Time.deltaTime);
                _spawnInterval = Mathf.Max(
                    config.minimumSpawnInterval,
                    baseSpawnInterval * (1f + config.newPrimeSlowFactor));
            }

            TickTargets(Time.deltaTime);

            if (_targets.Count == 0)
            {
                SpawnTarget();
                _spawnTimer = _spawnInterval;
                StateChanged?.Invoke();
                return;
            }

            _spawnTimer -= Time.deltaTime;
            if (_spawnTimer <= 0f)
            {
                SpawnTarget();
                _spawnTimer = _spawnInterval;
            }

            StateChanged?.Invoke();
        }

        public void ResetRun()
        {
            EnsureConfig();

            _targets.Clear();
            _inventory.Reset(config.maxInventorySize, config.startingPrimes);
            _timeRemaining = config.startingTime;
            _spawnInterval = config.initialSpawnInterval;
            _spawnTimer = _spawnInterval;
            _slowEffectTimer = 0f;
            _score = 0;
            _isGameOver = false;

            for (int index = 0; index < config.initialTargetCount; index++)
            {
                SpawnTarget();
            }

            StateChanged?.Invoke();
        }

        private void EnsureConfig()
        {
            if (config != null)
            {
                return;
            }

            config = ScriptableObject.CreateInstance<PrimeRunConfig>();
        }

        public PrimeCollectResult TryBankPrime(int targetIndex)
        {
            if (!TryGetTarget(targetIndex, out PrimeTarget target) || !target.IsPrime)
            {
                return PrimeCollectResult.Failed;
            }

            bool addedToInventory = _inventory.TryAdd(target.CurrentValue);
            _targets.RemoveAt(targetIndex);
            _timeRemaining += config.bonusTimeOnPrimeBank;
            _score += config.bankPrimeScore + (addedToInventory ? config.clearBonusScore : 0);

            if (addedToInventory)
            {
                _slowEffectTimer = config.newPrimeSlowDuration;
                _spawnTimer = Mathf.Min(_spawnTimer, _spawnInterval * (1f + config.newPrimeSlowFactor));
            }

            StateChanged?.Invoke();
            return addedToInventory ? PrimeCollectResult.AddedToInventory : PrimeCollectResult.ScoredOnly;
        }

        public bool TryDivideTarget(int targetIndex, int prime)
        {
            if (!_inventory.Contains(prime) || !TryGetTarget(targetIndex, out PrimeTarget target))
            {
                return false;
            }

            if (!target.TryApplyPrime(prime))
            {
                return false;
            }

            _score += config.successfulDivideScore;
            if (target.CurrentValue == 1)
            {
                _targets.RemoveAt(targetIndex);
                _score += config.clearBonusScore;
            }

            StateChanged?.Invoke();
            return true;
        }

        public int ClampTargetIndex(int targetIndex)
        {
            if (_targets.Count == 0)
            {
                return -1;
            }

            return Mathf.Clamp(targetIndex, 0, _targets.Count - 1);
        }

        private void SpawnTarget()
        {
            int value = PrimeSpawnGenerator.GenerateTargetValue(
                _inventory.Primes,
                config.minimumSpawnValue,
                config.maximumSpawnValue,
                config.primeTargetChance,
                config.maxFactorsPerTarget,
                config.maxRepeatedFactorCount);
            _targets.Add(new PrimeTarget(value));
        }

        private void TickTargets(float deltaTime)
        {
            for (int index = _targets.Count - 1; index >= 0; index--)
            {
                if (_targets[index].Tick(deltaTime, config.primeLifetime))
                {
                    _targets.RemoveAt(index);
                }
            }
        }

        private bool TryGetTarget(int targetIndex, out PrimeTarget target)
        {
            if (targetIndex < 0 || targetIndex >= _targets.Count)
            {
                target = null;
                return false;
            }

            target = _targets[targetIndex];
            return true;
        }

        private void EndRun()
        {
            _isGameOver = true;
            StateChanged?.Invoke();
            GameOver?.Invoke();
        }
    }
}
