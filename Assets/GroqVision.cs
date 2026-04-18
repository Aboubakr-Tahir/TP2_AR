using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI; // Ajout important pour l'UI classique

// Classes pour lire le JSON de Groq facilement
[System.Serializable]
public class GroqResponse { public Choice[] choices; }
[System.Serializable]
public class Choice { public Message message; }
[System.Serializable]
public class Message { public string content; }

public class GroqVision : MonoBehaviour
{
    [Header("Configuration Groq")]
    public string apiKey = "COLLE_TA_CLE_API_GROQ_ICI";

    [Header("Éléments de la scène")]
    public GameObject arCube;
    public Text texteEcran; // Lien vers ton texte UI (Utilise TMPro.TextMeshProUGUI si tu as choisi TextMeshPro)

    private string testImageUrl = "https://raw.githubusercontent.com/tensorflow/models/master/research/object_detection/test_images/image2.jpg";
    private bool aDejaEteAnalyse = false;

    public void AnalyserImage()
    {
        if (aDejaEteAnalyse) return;
        aDejaEteAnalyse = true;

        if (texteEcran != null) texteEcran.text = "Analyse de l'image en cours...";

        Debug.Log("Image détectée ! Envoi à l'IA Groq...");
        StartCoroutine(CallVisionAPI());
    }

    IEnumerator CallVisionAPI()
    {
        string url = "https://api.groq.com/openai/v1/chat/completions";

        string jsonBody = @"
        {
          ""model"": ""meta-llama/llama-4-scout-17b-16e-instruct"",
          ""messages"": [
            {
              ""role"": ""user"",
              ""content"": [
                {
                  ""type"": ""text"",
                  ""text"": ""What is in this image? Reply with only 3 words max in French.""
                },
                {
                  ""type"": ""image_url"",
                  ""image_url"": {
                    ""url"": """ + testImageUrl + @"""
                  }
                }
              ]
            }
          ],
          ""temperature"": 1,
          ""max_completion_tokens"": 1024,
          ""top_p"": 1,
          ""stream"": false,
          ""stop"": null
        }";

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", "Bearer " + apiKey);

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Erreur API : " + request.error);
                if (texteEcran != null) texteEcran.text = "Erreur de connexion IA";
                aDejaEteAnalyse = false;
            }
            else
            {
                // Lecture du JSON pour extraire uniquement la phrase
                GroqResponse response = JsonUtility.FromJson<GroqResponse>(request.downloadHandler.text);
                string resultatIA = response.choices[0].message.content;

                // Affichage sur l'écran
                if (texteEcran != null) texteEcran.text = "L'IA voit : " + resultatIA;

                // Le cube devient vert
                arCube.GetComponent<Renderer>().material.color = Color.green;
                Debug.Log("Succès !");
            }
        }
    }
}