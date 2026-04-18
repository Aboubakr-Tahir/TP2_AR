# 🐐 Mini Application de Réalité Augmentée avec Intelligence Artificielle (TP 2) (Groupe : Aboubakr Tahir et Younes Lyazidi)

## 📌 Introduction

Bienvenue dans le dépôt de mon **TP 2 : Mini Application de Réalité Augmentée avec Intelligence Artificielle**. Ce projet a été développé dans le cadre de ma 4ème année en Big data et système d'informations à l'**ENSA Berrechid**.

L'application établit un pont interactif en temps réel entre le monde physique (reconnaissance d'objets), la réalité augmentée (superposition virtuelle) et l'intelligence artificielle (analyse visuelle avancée).

## 🛠️ Technologies

- **Moteur 3D / AR :** Unity 6.4
- **Framework de Réalité Augmentée :** Vuforia Engine (Image Target)
- **Intelligence Artificielle :** API Groq (Modèle de Vision **LLaMA 4 Scout**)
- **Langage & Scripting :** C# (.NET)

## 🧠 Architecture & Intégration IA (LLaMA 4 Scout via Groq)

Le cœur de cette application repose sur un pipeline de traitement asynchrone hautement optimisé :

1. **Détection avec Vuforia :** La caméra de l'appareil scanne l'environnement à la recherche de l'image cible (_"the goat"_). Dès que la cible est détectée et suivie, Vuforia déclenche l'apparition d'un cube AR dynamique.
2. **Capture Visuelle :** L'application extrait une image du flux vidéo ou du contexte de la scène au moment de la détection.
3. **Requête Asynchrone :** Via le script `GroqVision.cs`, l'image est envoyée de façon asynchrone à l'API Groq.
4. **Analyse par LLaMA 4 Scout :** Le puissant modèle de vision LLaMA 4 Scout traite l'image pour comprendre son contenu (reconnaissance détaillée, contexte, description).
5. **Mise à Jour de l'UI :** La réponse textuelle générée par l'IA est récupérée et directement affichée sur l'interface utilisateur d'Unity en temps réel, sans bloquer le rendu 3D.

## 📸 Démonstration

_L'application en cours de fonctionnement :_

![Reconnaissance de l'image cible "the goat"](images/1.png)
_Apparition du cube AR une fois l'image cible détectée par Vuforia._

![Analyse de l'IA en temps réel](images/2.png)
_Mise à jour de l'UI avec le retour textuel du modèle LLaMA 4 Scout._

## 🚀 Installation & Utilisation

Pour cloner, configurer et tester ce projet localement, suivez ces étapes :

1. Assurez-vous d'avoir **Unity 6.4** installé via l'Unity Hub.
2. Clonez ce dépôt sur votre machine :
   ```bash
   git clone https://github.com/Aboubakr-Tahir/TP2_AR
   ```
3. Ouvrez le projet dans Unity.
4. **Configuration Vuforia :** Vérifiez que le fichier `VuforiaConfiguration.asset` contient bien votre clé de licence développeur Vuforia.
5. **Configuration Groq API :** Ouvrez le script `GroqVision.cs` ou inspectez le GameObject associé dans la scène `SampleScene.unity` pour y insérer votre clé API Groq.
6. Cliquez sur le bouton **Play** dans l'éditeur Unity, pointez votre webcam vers l'image _"the goat.png"_ et testez l'interaction IA !
