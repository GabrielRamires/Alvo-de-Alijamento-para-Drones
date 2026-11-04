using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ControleSaturacaoMouse : MonoBehaviour
{
    [Header("Referências da Imagem")]
    public RawImage rawImage;
    public TextMeshProUGUI textoHUD; // Se não usar mais, pode deixar vazio

    [Header("Arraste os Sliders Aqui")]
    public Slider sliderBrilho;
    public Slider sliderContraste;
    public Slider sliderGama;
    public Slider sliderNitidez;

    [Header("Arraste os Textos dos Valores Aqui")]
    public TextMeshProUGUI txtValorBrilho;
    public TextMeshProUGUI txtValorContraste;
    public TextMeshProUGUI txtValorGama;
    public TextMeshProUGUI txtValorNitidez;

    [Header("Configurações de Scroll")]
    [Range(0.01f, 0.5f)]
    public float sensibilidade = 0.1f;
    public float minSaturacao = 0f;
    public float maxSaturacao = 2f;

    private Material material;

    void Start()
    {
        if (rawImage != null && rawImage.material != null)
        {
            material = rawImage.material;
            AtualizarHUD(material.GetFloat("_Saturation"));
        }
    }

    void Update()
    {
        if (material != null)
        {
            // 1. Saturação pelo Scroll
            float inputScroll = Input.GetAxis("Mouse ScrollWheel") * sensibilidade;
            float valorAtual = material.GetFloat("_Saturation");
            valorAtual += inputScroll;
            valorAtual = Mathf.Clamp(valorAtual, minSaturacao, maxSaturacao);
            material.SetFloat("_Saturation", valorAtual);
            AtualizarHUD(valorAtual);

            // 2. Aplica os valores dos Sliders no Material
            if (sliderBrilho != null) material.SetFloat("_Brightness", sliderBrilho.value);
            if (sliderContraste != null) material.SetFloat("_Contrast", sliderContraste.value);
            if (sliderGama != null) material.SetFloat("_Gamma", sliderGama.value);

            // TRAVA DE SEGURANÇA NA NITIDEZ (Impede que a imagem quebre)
            if (sliderNitidez != null)
            {
                // O limite seguro para não estourar a imagem é 1.0
                float nitidezSegura = Mathf.Clamp(sliderNitidez.value, 0f, 1f);
                material.SetFloat("_Sharpness", nitidezSegura);
            }

            // 3. Atualiza os textos na tela automaticamente
            if (txtValorBrilho != null && sliderBrilho != null)
                txtValorBrilho.text = sliderBrilho.value.ToString("F2");

            if (txtValorContraste != null && sliderContraste != null)
                txtValorContraste.text = sliderContraste.value.ToString("F2");

            if (txtValorGama != null && sliderGama != null)
                txtValorGama.text = sliderGama.value.ToString("F2");

            if (txtValorNitidez != null && sliderNitidez != null)
                txtValorNitidez.text = sliderNitidez.value.ToString("F2");
        }
    }

    void AtualizarHUD(float valor)
    {
        if (textoHUD != null)
        {
            float porcentagem = valor * 100f;
            textoHUD.text = "Saturação: " + porcentagem.ToString("F0") + "%";
            if (valor <= 0.05f) textoHUD.color = Color.red;
            else textoHUD.color = Color.white;
        }
    }
}