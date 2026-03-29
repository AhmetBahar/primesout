using PrimeOut.Core;
using UnityEngine;

namespace PrimeOut.UI
{
    public sealed class PrimeRunImmediateDebugUI : MonoBehaviour
    {
        [SerializeField] private PrimeRunState runState;

        private Vector2 _scrollPosition;
        private int _selectedTargetIndex;
        private GUIStyle _panelStyle;
        private GUIStyle _labelStyle;
        private GUIStyle _buttonStyle;
        private GUIStyle _selectedButtonStyle;

        private void Awake()
        {
            if (runState == null)
            {
                runState = GetComponent<PrimeRunState>();
            }
        }

        private void OnGUI()
        {
            EnsureStyles();

            if (runState == null)
            {
                GUI.Label(new Rect(24f, 24f, 600f, 40f), "PrimeRunState reference missing.", _labelStyle);
                return;
            }

            float scale = Mathf.Clamp(Screen.width / 1600f, 0.8f, 1.15f);
            Matrix4x4 previousMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one * scale);

            float availableWidth = (Screen.width / scale) - 48f;
            float availableHeight = (Screen.height / scale) - 48f;
            float panelWidth = Mathf.Min(760f, availableWidth);
            float panelHeight = availableHeight;
            GUILayout.BeginArea(new Rect(24f, 24f, panelWidth, panelHeight), GUIContent.none, _panelStyle);
            GUILayout.Label($"TIME {runState.TimeRemaining:0.0}", _labelStyle);
            GUILayout.Label($"SCORE {runState.Score}", _labelStyle);
            GUILayout.Label($"INVENTORY {string.Join(", ", runState.Inventory)}", _labelStyle);
            GUILayout.Space(12f);

            GUILayout.Label("Targets", _labelStyle);
            float targetsHeight = Mathf.Clamp(panelHeight - 360f, 180f, 420f);
            _scrollPosition = GUILayout.BeginScrollView(_scrollPosition, GUILayout.Height(targetsHeight));
            for (int index = 0; index < runState.Targets.Count; index++)
            {
                PrimeTarget target = runState.Targets[index];
                string label = $"#{index}  {target.CurrentValue}";
                if (target.IsPrime)
                {
                    label += "  PRIME";
                }

                bool isSelected = _selectedTargetIndex == index;
                GUIStyle rowStyle = isSelected ? _selectedButtonStyle : _buttonStyle;
                if (GUILayout.Toggle(isSelected, label, rowStyle))
                {
                    _selectedTargetIndex = index;
                }
            }
            GUILayout.EndScrollView();

            GUILayout.Space(8f);
            GUILayout.Label("Actions", _labelStyle);

            GUI.enabled = runState.Targets.Count > 0;
            if (GUILayout.Button("Bank Selected Prime", _buttonStyle, GUILayout.Height(64f)))
            {
                runState.TryBankPrime(_selectedTargetIndex);
            }

            GUILayout.Space(8f);
            GUILayout.Label("Divide Selected Target", _labelStyle);
            GUILayout.BeginHorizontal();
            foreach (int prime in runState.Inventory)
            {
                if (GUILayout.Button(prime.ToString(), _buttonStyle, GUILayout.Height(64f), GUILayout.MinWidth(72f)))
                {
                    runState.TryDivideTarget(_selectedTargetIndex, prime);
                }
            }
            GUILayout.EndHorizontal();
            GUI.enabled = true;

            GUILayout.Space(10f);
            if (GUILayout.Button("Restart Run", _buttonStyle, GUILayout.Height(64f)))
            {
                _selectedTargetIndex = 0;
                runState.ResetRun();
            }

            if (runState.IsGameOver)
            {
                GUILayout.Space(12f);
                GUILayout.Label("RUN OVER", _labelStyle);
            }

            GUILayout.EndArea();
            GUI.matrix = previousMatrix;
        }

        private void EnsureStyles()
        {
            if (_labelStyle != null)
            {
                return;
            }

            _panelStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(20, 20, 20, 20)
            };

            _labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 24,
                fontStyle = FontStyle.Bold
            };

            _buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 22,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true
            };

            _selectedButtonStyle = new GUIStyle(_buttonStyle);
            _selectedButtonStyle.normal.textColor = Color.cyan;
        }
    }
}
