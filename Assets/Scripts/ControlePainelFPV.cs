using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ControlePainelFPV : MonoBehaviour
{
    [Header("Painel e Atalho")]
    public GameObject painelAjusteFPV;
    public KeyCode teclaAbrirFechar = KeyCode.Tab;
    public bool comecarEscondido = true;
    public Button botaoReset;

    [Header("Referências da Imagem")]
    public RawImage rawImage;
    public TextMeshProUGUI textoHUD;

    [Header("Sliders")]
    public Slider sliderBrilho;
    public Slider sliderContraste;
    public Slider sliderGama;
    public Slider sliderNitidez;
    public Slider sliderSombras;
    public Slider sliderRealces;

    [Header("Textos dos Valores")]
    public TextMeshProUGUI txtValorBrilho;
    public TextMeshProUGUI txtValorContraste;
    public TextMeshProUGUI txtValorGama;
    public TextMeshProUGUI txtValorNitidez;
    public TextMeshProUGUI txtValorSombras;
    public TextMeshProUGUI txtValorRealces;

    [Header("Configurações de Saturação (Scroll)")]
    [Range(0.01f, 0.5f)]
    public float sensibilidade = 0.042f;
    public float minSaturacao = 0f;
    public float maxSaturacao = 2f;

    [Header("Configurações de Zoom")]
    public KeyCode teclaZoom = KeyCode.Z;
    public float[] niveisZoom = new float[] { 1f, 2f, 4f };
    public TextMeshProUGUI txtZoom;
    public bool seguirMouse = true;
    [Range(1f, 30f)]
    public float suavizacaoZoom = 15f;

    private const string KEY_BRILHO = "FPV_Brilho";
    private const string KEY_CONTRASTE = "FPV_Contraste";
    private const string KEY_GAMA = "FPV_Gama";
    private const string KEY_NITIDEZ = "FPV_Nitidez";
    private const string KEY_SOMBRAS = "FPV_Sombras";
    private const string KEY_REALCES = "FPV_Realces";
    private const string KEY_SATURACAO = "FPV_Saturacao";

    private Material material;
    private int indiceZoom = 0;
    private Vector2 centroZoomAtual = new Vector2(0.5f, 0.5f);

    void Start()
    {
        if (niveisZoom == null || niveisZoom.Length == 0)
            niveisZoom = new float[] { 1f, 2f, 4f };

        if (painelAjusteFPV != null)
            painelAjusteFPV.SetActive(!comecarEscondido);

        if (botaoReset != null)
            botaoReset.onClick.AddListener(ResetarTudo);

        if (rawImage != null && rawImage.material != null)
        {
            material = rawImage.material;
            material.SetFloat("_Zoom", 1f);
            material.SetVector("_ZoomCenter", new Vector4(0.5f, 0.5f, 0f, 0f));
        }

        // Carrega a última calibração salva no computador
        CarregarAjustesSalvos();

        // Salva automaticamente sempre que algum slider for movido
        if (sliderBrilho != null)
            sliderBrilho.onValueChanged.AddListener(v => PlayerPrefs.SetFloat(KEY_BRILHO, v));
        if (sliderContraste != null)
            sliderContraste.onValueChanged.AddListener(v => PlayerPrefs.SetFloat(KEY_CONTRASTE, v));
        if (sliderGama != null)
            sliderGama.onValueChanged.AddListener(v => PlayerPrefs.SetFloat(KEY_GAMA, v));
        if (sliderNitidez != null)
            sliderNitidez.onValueChanged.AddListener(v => PlayerPrefs.SetFloat(KEY_NITIDEZ, v));
        if (sliderSombras != null)
            sliderSombras.onValueChanged.AddListener(v => PlayerPrefs.SetFloat(KEY_SOMBRAS, v));
        if (sliderRealces != null)
            sliderRealces.onValueChanged.AddListener(v => PlayerPrefs.SetFloat(KEY_REALCES, v));

        AtualizarTextoZoom();
    }

    void Update()
    {
        // 1. Abrir e fechar o painel no Tab
        if (Input.GetKeyDown(teclaAbrirFechar) && painelAjusteFPV != null)
        {
            painelAjusteFPV.SetActive(!painelAjusteFPV.activeSelf);
        }

        if (material == null) return;

        // 2. Alternar Zoom na tecla Z (1x -> 2x -> 4x -> 1x)
        if (Input.GetKeyDown(teclaZoom))
        {
            indiceZoom = (indiceZoom + 1) % niveisZoom.Length;
            float zoomAtual = niveisZoom[indiceZoom];
            material.SetFloat("_Zoom", zoomAtual);
            AtualizarTextoZoom();
        }

        // 3. Atualiza o centro do zoom para seguir o ponteiro do mouse
        if (seguirMouse && rawImage != null)
        {
            Canvas canvas = rawImage.canvas;
            Camera camEvento = (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                ? canvas.worldCamera
                : null;

            bool mouseSobrePainel = false;
            if (painelAjusteFPV != null && painelAjusteFPV.activeInHierarchy)
            {
                RectTransform rectPainel = painelAjusteFPV.GetComponent<RectTransform>();
                if (rectPainel != null)
                {
                    mouseSobrePainel = RectTransformUtility.RectangleContainsScreenPoint(
                        rectPainel, Input.mousePosition, camEvento);
                }
            }

            if (!mouseSobrePainel && RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rawImage.rectTransform, Input.mousePosition, camEvento, out Vector2 localPoint))
            {
                Rect rect = rawImage.rectTransform.rect;
                float u = Mathf.Clamp01(Mathf.InverseLerp(rect.xMin, rect.xMax, localPoint.x));
                float v = Mathf.Clamp01(Mathf.InverseLerp(rect.yMin, rect.yMax, localPoint.y));
                Vector2 alvoUV = new Vector2(u, v);

                centroZoomAtual = Vector2.Lerp(centroZoomAtual, alvoUV, Time.deltaTime * suavizacaoZoom);
                material.SetVector("_ZoomCenter", new Vector4(centroZoomAtual.x, centroZoomAtual.y, 0f, 0f));
            }
        }

        // 4. Informa ao shader a resolução real da câmera
        if (rawImage != null && rawImage.texture != null && rawImage.texture.width > 0)
        {
            float w = rawImage.texture.width;
            float h = rawImage.texture.height;
            material.SetVector("_TexelSize", new Vector4(1f / w, 1f / h, w, h));
        }

        // 5. Saturação pelo Scroll do Mouse (e salva automaticamente)
        float inputScroll = Input.GetAxis("Mouse ScrollWheel");
        if (inputScroll != 0f)
        {
            float valorAtual = material.GetFloat("_Saturation") + (inputScroll * sensibilidade);
            valorAtual = Mathf.Clamp(valorAtual, minSaturacao, maxSaturacao);
            material.SetFloat("_Saturation", valorAtual);
            PlayerPrefs.SetFloat(KEY_SATURACAO, valorAtual);
            AtualizarHUD(valorAtual);
        }

        // 6. Aplica os valores dos Sliders no Material
        if (sliderBrilho != null) material.SetFloat("_Brightness", sliderBrilho.value);
        if (sliderContraste != null) material.SetFloat("_Contrast", sliderContraste.value);
        if (sliderGama != null) material.SetFloat("_Gamma", sliderGama.value);
        if (sliderNitidez != null) material.SetFloat("_Sharpness", sliderNitidez.value);
        if (sliderSombras != null) material.SetFloat("_Shadows", sliderSombras.value);
        if (sliderRealces != null) material.SetFloat("_Highlights", sliderRealces.value);

        // 7. Atualiza os textos dos valores na tela
        if (txtValorBrilho != null && sliderBrilho != null)
            txtValorBrilho.text = sliderBrilho.value.ToString("F2");

        if (txtValorContraste != null && sliderContraste != null)
            txtValorContraste.text = sliderContraste.value.ToString("F2");

        if (txtValorGama != null && sliderGama != null)
            txtValorGama.text = sliderGama.value.ToString("F2");

        if (txtValorNitidez != null && sliderNitidez != null)
            txtValorNitidez.text = sliderNitidez.value.ToString("F2");

        if (txtValorSombras != null && sliderSombras != null)
            txtValorSombras.text = sliderSombras.value.ToString("F2");

        if (txtValorRealces != null && sliderRealces != null)
            txtValorRealces.text = sliderRealces.value.ToString("F2");
    }

    private void CarregarAjustesSalvos()
    {
        if (sliderBrilho != null) sliderBrilho.value = PlayerPrefs.GetFloat(KEY_BRILHO, 1f);
        if (sliderContraste != null) sliderContraste.value = PlayerPrefs.GetFloat(KEY_CONTRASTE, 1f);
        if (sliderGama != null) sliderGama.value = PlayerPrefs.GetFloat(KEY_GAMA, 1f);
        if (sliderNitidez != null) sliderNitidez.value = PlayerPrefs.GetFloat(KEY_NITIDEZ, 0f);
        if (sliderSombras != null) sliderSombras.value = PlayerPrefs.GetFloat(KEY_SOMBRAS, 0f);
        if (sliderRealces != null) sliderRealces.value = PlayerPrefs.GetFloat(KEY_REALCES, 0f);

        float satSalva = PlayerPrefs.GetFloat(KEY_SATURACAO, 1f);
        if (material != null)
            material.SetFloat("_Saturation", satSalva);

        AtualizarHUD(satSalva);
    }

    public void ResetarTudo()
    {
        if (sliderBrilho != null) sliderBrilho.value = 1f;
        if (sliderContraste != null) sliderContraste.value = 1f;
        if (sliderGama != null) sliderGama.value = 1f;
        if (sliderNitidez != null) sliderNitidez.value = 0f;
        if (sliderSombras != null) sliderSombras.value = 0f;
        if (sliderRealces != null) sliderRealces.value = 0f;

        indiceZoom = 0;
        centroZoomAtual = new Vector2(0.5f, 0.5f);

        if (material != null)
        {
            material.SetFloat("_Saturation", 1f);
            material.SetFloat("_Zoom", 1f);
            material.SetVector("_ZoomCenter", new Vector4(0.5f, 0.5f, 0f, 0f));
            AtualizarHUD(1f);
            AtualizarTextoZoom();
        }

        // Limpa apenas as chaves salvas pela câmera FPV
        PlayerPrefs.DeleteKey(KEY_BRILHO);
        PlayerPrefs.DeleteKey(KEY_CONTRASTE);
        PlayerPrefs.DeleteKey(KEY_GAMA);
        PlayerPrefs.DeleteKey(KEY_NITIDEZ);
        PlayerPrefs.DeleteKey(KEY_SOMBRAS);
        PlayerPrefs.DeleteKey(KEY_REALCES);
        PlayerPrefs.DeleteKey(KEY_SATURACAO);
        PlayerPrefs.Save();
    }

    void OnDisable()
    {
        PlayerPrefs.Save();
    }

    void AtualizarHUD(float valor)
    {
        if (textoHUD != null)
        {
            float porcentagem = valor * 100f;
            textoHUD.text = "Saturação: " + porcentagem.ToString("F0") + "%";
            textoHUD.color = valor <= 0.05f ? Color.red : Color.white;
        }
    }

    void AtualizarTextoZoom()
    {
        if (txtZoom != null && niveisZoom != null && niveisZoom.Length > 0)
        {
            txtZoom.text = "ZOOM: " + niveisZoom[indiceZoom].ToString("F0") + "x";
        }
    }
}