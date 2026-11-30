using MelonLoader;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[assembly: MelonInfo(typeof(MszGaslight.Core), "MszGaslight", "1.0.0", "gameknight963")]

namespace MszGaslight
{
    public class Core : MelonMod
    {
        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            if (sceneName != "Version 1.9 POST") return;
        }

        bool isUIOpen = false;

        public override void OnUpdate()
        {
            if (SceneManager.GetActiveScene().name != "Version 1.9 POST") return;
            if (Input.GetKeyDown(KeyCode.F8))
            {
                if (isUIOpen)
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                }
                else
                {
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                }
                isUIOpen = !isUIOpen;
            }
            if (Input.GetKeyDown(KeyCode.Return)) Display();

        }

        private Rect wndRect = new(50, 50, 250, 110);

        public override void OnGUI()
        {
            if (SceneManager.GetActiveScene().name != "Version 1.9 POST") return;
            if (!isUIOpen) return;
            wndRect = GUILayout.Window(0, wndRect, DrawWindowContents, "Gaslight");
        }

        string text = "";
        string speaker = "Kind";
        float inputDelaySeconds = 0f;
        string inputDelayStr = "0";

        private void DrawWindowContents(int windowID)
        {
            GUILayout.Label("Dialogue Text");
            text = GUILayout.TextField(text, GUILayout.Height(40));

            GUILayout.Label("Speaker (Kind or Kiri)");
            speaker = GUILayout.TextField(speaker);

            GUILayout.Label("Input Delay (seconds)");

            string input = GUILayout.TextField(inputDelayStr);

            if (input == "" || float.TryParse(input, out _))
            {
                inputDelayStr = input;

                if (float.TryParse(input, out float parsed))
                    inputDelaySeconds = parsed;
            }

            if (GUILayout.Button("Submit"))
                Display();

            GUI.DragWindow();
        }

        void Display()
        {
            MelonCoroutines.Start(DisplayRoutine());
        }

        IEnumerator DisplayRoutine()
        {
            DialogueManager manager = DialogueManager.instance;

            DialogueTree tree = DialogueTree.ActiveTree ?? UnityEngine.Object.FindObjectOfType<DialogueTree>();

            if (manager == null || tree == null)
            {
                LoggerInstance.Error($"Manager: {manager != null}, Tree: {tree != null}");
                yield break;
            }

            yield return new WaitForSeconds(inputDelaySeconds);

            DialogueNode node = ScriptableObject.CreateInstance<DialogueNode>();
            node.dialogueText = text;
            node.speakerName = speaker;

            manager.isTalking = true;
            tree.PlayNode(node);
        }
    }
}