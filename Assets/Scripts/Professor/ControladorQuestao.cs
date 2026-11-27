using System.Collections.Generic;
using UnityEngine;

public class ControladorQuestao : MonoBehaviour
{

    // Mapa de ID da questão e se foi respondida corretamente (true) ou não (false)
    private Dictionary<string, bool> respostas = new Dictionary<string, bool>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }


    public void RegistrarResposta(string idQuestao, bool acertou)
    {
        respostas[idQuestao] = acertou;
        Debug.Log($"Questão {idQuestao}: {(acertou ? "Acertou" : "Errou")}");
    }

    public bool FoiRespondida(string idQuestao)
    {
        return respostas.ContainsKey(idQuestao);
    }
    

    public bool Acertou(string idQuestao)
    {
        return respostas.TryGetValue(idQuestao, out bool acertou) && acertou;
    }

    public int GetAcertos()
    {
        int acertos = 0;
        foreach (var par in respostas)
            if (par.Value) acertos++;

        Debug.Log($"Total respondidas: {respostas.Count}, acertos: {acertos}, erros: {respostas.Count - acertos}");

        return acertos;
    }
}
