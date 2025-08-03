# WebAppHabitudes

Application ASP.NET Core 8 pour la gestion des habitudes personnelles, utilisant Entity Framework Core et SQLite.

## Fonctionnalités

- API RESTful pour la gestion des habitudes (CRUD)
- Architecture en couches : Modèle, Service, Contrôleur, Data
- Base de données SQLite avec migrations Entity Framework Core
- Documentation interactive via Swagger

## Installation

1. **Cloner le dépôt**

2. **Restaurer les packages NuGet**

3. **Configurer la base de données**
- Le fichier `appsettings.json` contient la chaîne de connexion :
  ```json
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=habitudes.db"
  }
  ```

4. **Appliquer les migrations**

5. **Lancer l’application**

L’API sera accessible sur `https://localhost:5001` et la documentation Swagger sur `/swagger`.

## Structure du projet

## Endpoints principaux

| Méthode | Endpoint                | Description                        |
|---------|-------------------------|------------------------------------|
| GET     | /api/habitudes          | Liste toutes les habitudes         |
| GET     | /api/habitudes/{id}     | Détail d’une habitude              |
| POST    | /api/habitudes          | Crée une nouvelle habitude         |
| PUT     | /api/habitudes/{id}     | Met à jour une habitude            |
| DELETE  | /api/habitudes/{id}     | Supprime une habitude              |

## Exemple de données (mock)

## Commandes Entity Framework utiles

## Bonnes pratiques appliquées

- Séparation des responsabilités (Clean Architecture)
- Utilisation de l’injection de dépendances
- Gestion des erreurs HTTP appropriée dans le contrôleur
- Code lisible, maintenable et évolutif

---

N’hésite pas à adapter ce fichier à tes besoins spécifiques (nom, contact, licence, etc.) avant publication sur GitHub.