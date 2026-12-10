using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SimuladorTrafico.UI;

namespace SimuladorTrafico.Editor
{
    public static class MainMenuSetupTool
    {
        private const string NombrePanelMenu = "Panel_MenuInicio";
        private const string NombrePanelTutorial = "Panel_Tutorial";
        private const string NombrePanelCreditos = "Panel_Creditos";

        private static readonly string[] NombresHud =
        {
            "Panel_Controles",
            "Panel_Metricas",
            "Panel_Botones"
        };

        [MenuItem("Simulador/Armar Menú de Inicio en Canvas")]
        public static void ArmarMenuDeInicio()
        {
            Canvas canvas = BuscarCanvasPrincipal();
            if (canvas == null)
            {
                EditorUtility.DisplayDialog(
                    "Canvas no encontrado",
                    "No se encontró ningún Canvas en la escena activa. Abrí SampleScene antes de ejecutar esta herramienta.",
                    "Aceptar");
                return;
            }

            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Armar Menú de Inicio en Canvas");

            TMP_FontAsset fuente = ObtenerFuenteTMP();
            Sprite spriteTarjeta = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

            // Elimina paneles previos del menú para evitar duplicados al re-ejecutar
            EliminarHijoSiExiste(canvas.transform, NombrePanelMenu);
            EliminarHijoSiExiste(canvas.transform, NombrePanelTutorial);
            EliminarHijoSiExiste(canvas.transform, NombrePanelCreditos);

            MainMenuController controller = canvas.GetComponent<MainMenuController>();
            if (controller == null)
            {
                controller = Undo.AddComponent<MainMenuController>(canvas.gameObject);
            }

            // 1. Panel_MenuInicio
            GameObject panelMenu = CrearPanelPantallaCompleta(
                NombrePanelMenu,
                canvas.transform,
                new Color(0f, 0f, 0f, 0.72f),
                canvas.gameObject.layer);

            RectTransform cardMenu = CrearTarjetaCentral(
                "Contenedor_Menu",
                panelMenu.transform,
                new Vector2(860f, 560f),
                new Color(0.08f, 0.10f, 0.14f, 0.90f),
                spriteTarjeta,
                padding: 45,
                spacing: 22);

            CrearTextoTMP(
                "Txt_Titulo",
                cardMenu,
                "Simulador de Tráfico - Av. Pellegrini y Av. Francia",
                40f,
                FontStyles.Bold,
                Color.white,
                TextAlignmentOptions.Center,
                fuente,
                new Vector2(760f, 110f));

            CrearTextoTMP(
                "Txt_Subtitulo",
                cardMenu,
                "Modelo de Intersección Vial en Tiempo Real — Rosario",
                22f,
                FontStyles.Normal,
                new Color(0.75f, 0.84f, 0.94f, 1f),
                TextAlignmentOptions.Center,
                fuente,
                new Vector2(760f, 38f));

            Button btnJugar = CrearBotonTMP(
                "Btn_Jugar",
                cardMenu,
                "Jugar",
                new Color(0.16f, 0.58f, 0.34f, 1f),
                new Vector2(360f, 66f),
                28f,
                spriteTarjeta,
                fuente);

            Button btnTutorial = CrearBotonTMP(
                "Btn_Tutorial",
                cardMenu,
                "Tutorial",
                new Color(0.20f, 0.38f, 0.62f, 1f),
                new Vector2(360f, 62f),
                26f,
                spriteTarjeta,
                fuente);

            Button btnCreditos = CrearBotonTMP(
                "Btn_Creditos",
                cardMenu,
                "Créditos",
                new Color(0.26f, 0.29f, 0.36f, 1f),
                new Vector2(360f, 62f),
                26f,
                spriteTarjeta,
                fuente);

            // 2. Panel_Tutorial
            GameObject panelTutorial = CrearPanelPantallaCompleta(
                NombrePanelTutorial,
                canvas.transform,
                new Color(0f, 0f, 0f, 0.78f),
                canvas.gameObject.layer);

            RectTransform cardTutorial = CrearTarjetaCentral(
                "Contenedor_Tutorial",
                panelTutorial.transform,
                new Vector2(960f, 650f),
                new Color(0.08f, 0.10f, 0.14f, 0.95f),
                spriteTarjeta,
                padding: 48,
                spacing: 24);

            CrearTextoTMP(
                "Txt_TituloTutorial",
                cardTutorial,
                "Tutorial de Uso",
                36f,
                FontStyles.Bold,
                Color.white,
                TextAlignmentOptions.Center,
                fuente,
                new Vector2(860f, 52f));

            string textoTutorial =
                "<b>• Sliders de Tráfico y Semáforos:</b> Modificá en tiempo real la tasa de llegada de autos por avenida (autos/min), la duración de la luz verde de Av. Pellegrini y Av. Francia (seg), la velocidad máxima y la distancia de seguridad.\n\n" +
                "<b>• Escala de Tiempo y Controles:</b> Acelerá o ralentizá la simulación con el slider de Escala de Tiempo. Podés Pausar/Reanudar, Reiniciar la escena o Silenciar el audio desde la barra inferior.\n\n" +
                "<b>• Cámaras:</b> Usá los botones <b>Cámara 1, 2 y 3</b> o las teclas <b>1, 2 y 3</b> del teclado para alternar entre la vista general y las esquinas del cruce.";

            CrearTextoTMP(
                "Txt_ContenidoTutorial",
                cardTutorial,
                textoTutorial,
                23f,
                FontStyles.Normal,
                new Color(0.92f, 0.94f, 0.97f, 1f),
                TextAlignmentOptions.TopLeft,
                fuente,
                new Vector2(860f, 360f));

            Button btnVolverTutorial = CrearBotonTMP(
                "Btn_VolverTutorial",
                cardTutorial,
                "Volver",
                new Color(0.24f, 0.36f, 0.54f, 1f),
                new Vector2(280f, 60f),
                26f,
                spriteTarjeta,
                fuente);

            // 3. Panel_Creditos
            GameObject panelCreditos = CrearPanelPantallaCompleta(
                NombrePanelCreditos,
                canvas.transform,
                new Color(0f, 0f, 0f, 0.78f),
                canvas.gameObject.layer);

            RectTransform cardCreditos = CrearTarjetaCentral(
                "Contenedor_Creditos",
                panelCreditos.transform,
                new Vector2(780f, 540f),
                new Color(0.08f, 0.10f, 0.14f, 0.95f),
                spriteTarjeta,
                padding: 48,
                spacing: 24);

            CrearTextoTMP(
                "Txt_TituloCreditos",
                cardCreditos,
                "Créditos",
                36f,
                FontStyles.Bold,
                Color.white,
                TextAlignmentOptions.Center,
                fuente,
                new Vector2(680f, 52f));

            string textoCreditos =
                "<b>Simulador de Tráfico e Intersección Vial</b>\n" +
                "Av. Pellegrini y Av. Francia — Rosario\n\n" +
                "<b>Autor/a:</b> [Tu Nombre y Apellido]\n" +
                "<b>Materia / Universidad:</b> Simuladores — [Tu Universidad]\n" +
                "<b>Año:</b> 2026";

            CrearTextoTMP(
                "Txt_ContenidoCreditos",
                cardCreditos,
                textoCreditos,
                25f,
                FontStyles.Normal,
                new Color(0.92f, 0.94f, 0.97f, 1f),
                TextAlignmentOptions.Center,
                fuente,
                new Vector2(680f, 250f));

            Button btnVolverCreditos = CrearBotonTMP(
                "Btn_VolverCreditos",
                cardCreditos,
                "Volver",
                new Color(0.24f, 0.36f, 0.54f, 1f),
                new Vector2(280f, 60f),
                26f,
                spriteTarjeta,
                fuente);

            // Conectar eventos persistentes en el Inspector
            UnityEventTools.AddVoidPersistentListener(btnJugar.onClick, controller.Jugar);
            UnityEventTools.AddVoidPersistentListener(btnTutorial.onClick, controller.AbrirTutorial);
            UnityEventTools.AddVoidPersistentListener(btnCreditos.onClick, controller.AbrirCreditos);
            UnityEventTools.AddVoidPersistentListener(btnVolverTutorial.onClick, controller.VolverAlMenu);
            UnityEventTools.AddVoidPersistentListener(btnVolverCreditos.onClick, controller.VolverAlMenu);

            // Recolectar HUD existente
            List<GameObject> hudEncontrado = BuscarPanelesHud(canvas.transform);

            // Asignar referencias serializadas en MainMenuController
            SerializedObject so = new SerializedObject(controller);
            so.FindProperty("panelMenuInicio").objectReferenceValue = panelMenu;
            so.FindProperty("panelTutorial").objectReferenceValue = panelTutorial;
            so.FindProperty("panelCreditos").objectReferenceValue = panelCreditos;

            SerializedProperty hudProp = so.FindProperty("hudSimulacion");
            hudProp.arraySize = hudEncontrado.Count;
            for (int i = 0; i < hudEncontrado.Count; i++)
            {
                hudProp.GetArrayElementAtIndex(i).objectReferenceValue = hudEncontrado[i];
            }

            so.ApplyModifiedProperties();

            // Estado inicial en escena: solo Panel_MenuInicio visible
            panelMenu.SetActive(true);
            panelTutorial.SetActive(false);
            panelCreditos.SetActive(false);

            panelMenu.transform.SetAsLastSibling();
            panelTutorial.transform.SetAsLastSibling();
            panelCreditos.transform.SetAsLastSibling();

            EditorUtility.SetDirty(controller);
            EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
            Undo.CollapseUndoOperations(undoGroup);

            Selection.activeGameObject = canvas.gameObject;

            Debug.Log($"[MainMenuSetupTool] Menú armado en '{canvas.name}'. Elementos conectados a hudSimulacion: {hudEncontrado.Count}.");

            EditorUtility.DisplayDialog(
                "Menú de Inicio creado",
                $"Se crearon Panel_MenuInicio, Panel_Tutorial y Panel_Creditos en '{canvas.name}', con todos los botones y {hudEncontrado.Count} paneles del HUD conectados al MainMenuController.\n\nRecordá guardar la escena con Ctrl+S.",
                "Aceptar");
        }

        private static Canvas BuscarCanvasPrincipal()
        {
            Canvas[] canvases = Object.FindObjectsOfType<Canvas>(true);
            if (canvases == null || canvases.Length == 0) return null;

            for (int i = 0; i < canvases.Length; i++)
            {
                if (canvases[i].name == "Canvas")
                {
                    return canvases[i];
                }
            }

            return canvases[0];
        }

        private static List<GameObject> BuscarPanelesHud(Transform canvasTransform)
        {
            List<GameObject> lista = new List<GameObject>();

            for (int i = 0; i < NombresHud.Length; i++)
            {
                Transform encontrado = BuscarRecursivo(canvasTransform, NombresHud[i]);
                if (encontrado != null)
                {
                    lista.Add(encontrado.gameObject);
                }
                else
                {
                    Debug.LogWarning($"[MainMenuSetupTool] No se encontró '{NombresHud[i]}' dentro de Canvas. Si tiene otro nombre, arrastralo manualmente a hudSimulacion.");
                }
            }

            return lista;
        }

        private static Transform BuscarRecursivo(Transform raiz, string nombre)
        {
            for (int i = 0; i < raiz.childCount; i++)
            {
                Transform hijo = raiz.GetChild(i);
                if (hijo.name == nombre) return hijo;

                Transform nieto = BuscarRecursivo(hijo, nombre);
                if (nieto != null) return nieto;
            }

            return null;
        }

        private static void EliminarHijoSiExiste(Transform padre, string nombre)
        {
            Transform existente = padre.Find(nombre);
            if (existente != null)
            {
                Undo.DestroyObjectImmediate(existente.gameObject);
            }
        }

        private static TMP_FontAsset ObtenerFuenteTMP()
        {
            if (TMP_Settings.defaultFontAsset != null)
            {
                return TMP_Settings.defaultFontAsset;
            }

            string[] guids = AssetDatabase.FindAssets("t:TMP_FontAsset");
            if (guids != null && guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            }

            return null;
        }

        private static GameObject CrearPanelPantallaCompleta(string nombre, Transform padre, Color colorFondo, int layer)
        {
            GameObject panel = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            panel.layer = layer;
            Undo.RegisterCreatedObjectUndo(panel, "Crear " + nombre);

            RectTransform rt = panel.GetComponent<RectTransform>();
            rt.SetParent(padre, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Image img = panel.GetComponent<Image>();
            img.color = colorFondo;
            img.raycastTarget = true;

            return panel;
        }

        private static RectTransform CrearTarjetaCentral(
            string nombre,
            Transform padre,
            Vector2 tamanio,
            Color colorFondo,
            Sprite sprite,
            int padding,
            float spacing)
        {
            GameObject card = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(VerticalLayoutGroup));
            card.layer = padre.gameObject.layer;

            RectTransform rt = card.GetComponent<RectTransform>();
            rt.SetParent(padre, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = tamanio;

            Image img = card.GetComponent<Image>();
            img.sprite = sprite;
            img.type = sprite != null ? Image.Type.Sliced : Image.Type.Simple;
            img.color = colorFondo;

            VerticalLayoutGroup layout = card.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(padding, padding, padding, padding);
            layout.spacing = spacing;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            return rt;
        }

        private static TextMeshProUGUI CrearTextoTMP(
            string nombre,
            Transform padre,
            string texto,
            float fontSize,
            FontStyles estilo,
            Color color,
            TextAlignmentOptions alineacion,
            TMP_FontAsset fuente,
            Vector2 tamanioPreferido)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI), typeof(LayoutElement));
            go.layer = padre.gameObject.layer;

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(padre, false);
            rt.sizeDelta = tamanioPreferido;

            LayoutElement le = go.GetComponent<LayoutElement>();
            le.preferredWidth = tamanioPreferido.x;
            le.preferredHeight = tamanioPreferido.y;

            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            if (fuente != null) tmp.font = fuente;
            tmp.text = texto;
            tmp.fontSize = fontSize;
            tmp.fontStyle = estilo;
            tmp.color = color;
            tmp.alignment = alineacion;
            tmp.enableWordWrapping = true;
            tmp.raycastTarget = false;

            return tmp;
        }

        private static Button CrearBotonTMP(
            string nombre,
            Transform padre,
            string etiqueta,
            Color colorFondo,
            Vector2 tamanio,
            float fontSize,
            Sprite sprite,
            TMP_FontAsset fuente)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.layer = padre.gameObject.layer;

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(padre, false);
            rt.sizeDelta = tamanio;

            LayoutElement le = go.GetComponent<LayoutElement>();
            le.preferredWidth = tamanio.x;
            le.preferredHeight = tamanio.y;

            Image img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.type = sprite != null ? Image.Type.Sliced : Image.Type.Simple;
            img.color = colorFondo;

            Button btn = go.GetComponent<Button>();
            btn.targetGraphic = img;

            ColorBlock colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.92f, 0.92f, 0.92f, 1f);
            colors.pressedColor = new Color(0.75f, 0.75f, 0.75f, 1f);
            colors.selectedColor = Color.white;
            btn.colors = colors;

            GameObject txtGo = new GameObject("Text (TMP)", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            txtGo.layer = padre.gameObject.layer;

            RectTransform txtRt = txtGo.GetComponent<RectTransform>();
            txtRt.SetParent(go.transform, false);
            txtRt.anchorMin = Vector2.zero;
            txtRt.anchorMax = Vector2.one;
            txtRt.offsetMin = new Vector2(12f, 4f);
            txtRt.offsetMax = new Vector2(-12f, -4f);

            TextMeshProUGUI tmp = txtGo.GetComponent<TextMeshProUGUI>();
            if (fuente != null) tmp.font = fuente;
            tmp.text = etiqueta;
            tmp.fontSize = fontSize;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;

            return btn;
        }
    }
}
