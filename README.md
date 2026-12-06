<h1 align="center">MIKAILOUU</h1>

<p align="center"><i>Retrouvez et suivez vos animés et mangas dans une seule application.</i></p>

MIKAILOUU est une application de bureau multiplateforme construite avec Avalonia UI et .NET 10. Elle permet de parcourir, suivre et consulter des animés et mangas, avec synchronisation des listes via MyAnimeList et AniList.

<details open>
  <summary><b>Show preview</b></summary>

![UI Preview](https://i.imgur.com/LwbPosb.png)
![UI Preview](https://i.imgur.com/Xdv1ckr.png)
![Manga main page](docs/screenshots/manga-browse.jpg)
![Explore manga by genre](docs/screenshots/manga-explore.jpg)
![Manga reader](docs/screenshots/manga-reader.jpg)

</details>

## Features

- **MyAnimeList/AniList Integration**: OAuth login to fetch and sync your anime and manga lists.
- **Watching Episodes In-App**: Browse, download and watch episodes directly in MIKAILOUU.
- **Anime List Management**: View, filter, and search your anime.
- **Automatic Episode Tracking**: automatically detects the anime videos you watch on your computer and synchronizes your progress.
- **Episode Search**: Search for episodes and watch them without leaving the app.
- **Airing Calendar**: See when the anime you follow airs next.
- **Stats**: Overview of your watching statistics.
- **Discord Rich Presence**: Show what you are watching on Discord.
- [Planned] **Notification System**: Be automatically notified whenever a new anime or episode releases.

### Manga

- **Anime/Manga Switch**: One toggle in the sidebar turns the main page, details, library and profile into their manga versions (chapters instead of episodes, Reading / Plan to Read).
- **Manga List Management**: Track status, score and chapters read on MyAnimeList or AniList.
- **Reading In-App**: Read English chapters from [MangaDex](https://mangadex.org) with a page counter, arrow-key page turning and a fullscreen mode. Progress is saved to your list as you go.
- **Official Chapters**: Licensed series whose chapters are published on official sites (like Manga UP!) open in the publisher's own reader, embedded in MIKAILOUU.
- **Explore**: Browse manga by genre, tag, format (manga, manhwa, manhua, one-shot, light novel), status and popularity.
- **From Anime to Manga**: Jump from an anime straight to the manga it was adapted from.

## Installation et lancement

### Prérequis

- SDK .NET 10
- Git
- VS Code (facultatif, pour Live Share)

### Récupérer le projet

```bash
git clone <URL_DU_DEPOT>
cd Mikailouu
```

### Identifiants des services

Les identifiants `CLIENT_ID` MyAnimeList et AniList présents dans le code sont des identifiants publics d’application OAuth, pas des mots de passe ni des jetons d’accès. Les jetons des utilisateurs sont obtenus lors de la connexion et ne doivent jamais être ajoutés au dépôt.

Le projet n’utilise actuellement pas de fichier `.env`; `.env.example` est un modèle informatif vide. Si une future fonctionnalité introduit des secrets, ils devront être fournis hors du dépôt et ajoutés à `.gitignore`.

### Restaurer, compiler et lancer

```bash
dotnet restore
dotnet build
dotnet run --project Mikailouu.csproj
```

## Structure du projet

| Dossier/fichier | Rôle |
| --- | --- |
| `Views/` | Fenêtres, vues et composants Avalonia |
| `ViewModels/` | État et commandes de l’interface |
| `Services/` | Authentification, API, lecture et logique applicative |
| `Models/` | Modèles de données |
| `Resources/` | Icônes, images et ressources visuelles |
| `docs/` | Documentation et captures d’écran |
| `Mikailouu.csproj` | Cible .NET et dépendances |

## Contributing

Les contributions se font par branche et pull request. Ne poussez jamais directement sur `main`.

1. Créez une branche dédiée à la fonctionnalité ou au correctif :
   ```bash
   git switch main
   git pull
   git switch -c feature/nom-court
   ```
2. Faites des commits avec des messages descriptifs.
3. Poussez votre branche et ouvrez une pull request vers `main` :
   ```bash
   git push -u origin feature/nom-court
   ```
4. Attendez la revue et les vérifications avant fusion.

## Collaboration avec Live Share

Ouvrez le dossier dans VS Code, démarrez **Live Share: Start Collaboration Session**, puis partagez le lien uniquement avec la personne invitée. Le fichier `.vsls.json` exclut les fichiers `.env`, les jetons, les clés privées et les fichiers ignorés par Git. Vérifiez les permissions avant de partager un terminal.

MIKAILOUU est une application de bureau Avalonia, pas un serveur web persistant : aucun port applicatif local n’est requis pour la collaboration. Si un serveur local est ajouté ultérieurement, partagez uniquement son port réel avec **Live Share: Share Server**.

## Troubleshooting

If something doesn't work after updating to newer version, it's most likely cache issue. You can wipe cache manually by going into app installation directory. Most likely `C:\Users\[user]\AppData\Local\Mikailouu`.
Delete folders `tokens`, `cache` and `ImageCache`. Note that `cache` and `ImageCache` are wiped automatically after every update.

## Acknowledgments

- Built with [Avalonia UI](https://avaloniaui.net/).
- Manga chapters via the [MangaDex API](https://api.mangadex.org/docs/); genre and tag browsing via the [AniList API](https://docs.anilist.co/).

## Disclaimer

This project is intended for educational and informational purposes only.

The application does not host, store, or distribute any media content. All content is provided by third-party sources that are not affiliated with this project. The project simply acts as a client interface for publicly accessible resources on the internet.

The developer does not control, own, or take responsibility for any content provided by external services. Availability, legality, and licensing of such content are determined solely by the respective content providers.

Users are responsible for ensuring that their use of this software complies with all applicable local laws and regulations. The developer assumes no liability for misuse of this project.

---

## Copyright & DMCA

If you are a copyright owner or authorized agent and believe that content accessible through this project infringes your rights, please direct your request to the appropriate content hosting provider.

This project does not host any content and therefore cannot remove or modify externally hosted material.

---

## Contact

For questions or concerns regarding this repository, please open an issue on GitHub.



## Attribution & License

MIKAILOUU is a renamed fork of [Aniki](https://github.com/TrueTheos/Aniki) by TrueTheos, distributed under the **GNU GPL v3** (see `LICENSE`). The original copyright notices are kept, and this version is modified from the original (rebranding, auto-update disabled). Any redistribution must stay under GPL-3.0 with source available.
