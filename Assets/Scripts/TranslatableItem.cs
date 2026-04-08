using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class TranslatableItem : MonoBehaviour
{
    [SerializeField] private string _key;

    private Text _text;
    private ITranslationService _i18n;

    private void Awake()
    {
        // Obtenemos el objeto inyectado
        this._i18n = AppContainer.Get<ITranslationService>();

        // Obtenemos el componente Text del GameObject
        this._text = GetComponent<Text>();

        // Establecemos el valor del componente
        this._text.text = this._i18n.Get(this._key);
    }
}
