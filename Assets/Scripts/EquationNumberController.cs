using UnityEngine;
using TMPro;

public class EquationNumberController : MonoBehaviour
{
    [Header("Referências aos números da equação")]
    [SerializeField] private TMP_Text number1Text;
    [SerializeField] private TMP_Text number2Text;
    [SerializeField] private TMP_Text number3Text;

    [Header("Grupos de moléculas do monitor")]
    [SerializeField] private Transform hydrogenMolecules;
    [SerializeField] private Transform oxygenMolecules;
    [SerializeField] private Transform waterMolecules;

    [Header("Limites dos coeficientes")]
    [SerializeField] private int minimumCoefficient = 1;
    [SerializeField] private int maximumCoefficient = 9;

    private void Start()
    {
        // Sincroniza as moléculas com os números iniciais da equação.
        RefreshAllMolecules();
    }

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

        // Atualiza as moléculas correspondentes ao número modificado.
        UpdateMoleculeGroup(index, newValue);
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

    private void RefreshAllMolecules()
    {
        RefreshMoleculeGroup(0, number1Text);
        RefreshMoleculeGroup(1, number2Text);
        RefreshMoleculeGroup(2, number3Text);
    }

    private void UpdateMoleculeGroup(int index, int amount)
    {
        TMP_Text targetText = GetCoefficientText(index);

        if (targetText == null)
            return;

        RefreshMoleculeGroup(index, targetText);
    }

    private void RefreshMoleculeGroup(int index, TMP_Text coefficientText)
    {
        Transform moleculeGroup = GetMoleculeGroup(index);

        if (coefficientText == null || moleculeGroup == null)
        {
            Debug.LogWarning(
                "Referência ausente para o grupo de moléculas " + index);
            return;
        }

        if (!int.TryParse(
            coefficientText.text.Trim(),
            out int moleculeCount))
        {
            Debug.LogWarning(
                "Não foi possível interpretar o coeficiente " + index);
            return;
        }

        int availableCount = moleculeGroup.childCount;

        int visibleCount = Mathf.Clamp(
            moleculeCount, 0, availableCount);

        if (moleculeCount > availableCount)
        {
            Debug.LogWarning(
                "O grupo de moléculas " + index +
                " possui menos objetos do que o coeficiente solicitado.");
        }

        // Ativa os primeiros objetos e desativa os restantes.
        for (int i = 0; i < availableCount; i++)
        {
            moleculeGroup.GetChild(i).gameObject.SetActive(
                i < visibleCount);
        }
    }

    private Transform GetMoleculeGroup(int index)
    {
        switch (index)
        {
            case 0:
                return hydrogenMolecules;

            case 1:
                return oxygenMolecules;

            case 2:
                return waterMolecules;

            default:
                return null;
        }
    }
}
