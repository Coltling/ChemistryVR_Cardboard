using UnityEngine;
using TMPro;

public class EquationNumberController : MonoBehaviour
{
    [Header("Referências aos números da equação")]
    [SerializeField] private TMP_Text number1Text;
    [SerializeField] private TMP_Text number2Text;
    [SerializeField] private TMP_Text number3Text;

    [Header("Limites dos coeficientes")]
    [SerializeField] private int minimumCoefficient = 1;
    [SerializeField] private int maximumCoefficient = 9;

    public void ChangeCoefficient(int index, int amount)
    {
        TMP_Text targetText = GetCoefficientText(index);

        if (targetText == null)
        {
            Debug.LogError(
                "Não foi encontrada a referência do coeficiente " + index);
            return;
        }

        if (!int.TryParse(targetText.text.Trim(), out int currentValue))
        {
            Debug.LogWarning(
                "Texto do coeficiente inválido: " + targetText.text);
            return;
        }

        int newValue = Mathf.Clamp(
            currentValue + amount,
            minimumCoefficient,
            maximumCoefficient
        );

        targetText.text = newValue.ToString();
    }

    public bool CanChangeCoefficient(int index, int amount)
    {
        TMP_Text targetText = GetCoefficientText(index);

        if (targetText == null)
            return false;

        if (!int.TryParse(targetText.text.Trim(), out int currentValue))
            return false;

        int newValue = Mathf.Clamp(
            currentValue + amount,
            minimumCoefficient,
            maximumCoefficient
        );

        return newValue != currentValue;
    }

    private TMP_Text GetCoefficientText(int index)
    {
        switch (index)
        {
            case 0:
                return number1Text;

            case 1:
                return number2Text;

            case 2:
                return number3Text;

            default:
                return null;
        }
    }
}