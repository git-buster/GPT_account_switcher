# Historique local commun

GPT Switcher 0.6.26 · Auteur : git-buster

Nécessite Windows 10/11, .NET Framework 4.8 et un client officiel complet compatible, avec son outil Codex officiel. L’historique commun nécessite un disque local adapté, généralement NTFS. Les clients incompatibles sont refusés lors de la vérification.

1. Quittez l’ancienne version du switcher, puis lancez **ChatGPTAccountSwitcher.exe** dans ce dossier. Conservez le fichier `.exe.config` à côté. Aucune installation n’est nécessaire.
2. Cliquez sur l’icône de notification, avec l’un ou l’autre bouton, puis choisissez **Organiser l’historique local**.
3. Laissez **Utiliser un historique local commun** coché. Attendez la fin des travaux importants avant de confirmer **Fermer et organiser** : toutes les applications officielles ChatGPT/Codex compatibles de cette session Windows seront fermées, y compris cette discussion. Le switcher reste ouvert. Ne relancez pas les clients pendant l’opération.
4. Attendez le message de fin, puis ouvrez vos comptes. Les comptes existants et les nouveaux comptes vides utilisent automatiquement la même source locale. Un compte ayant déjà un historique indépendant nécessite une nouvelle organisation hors ligne.
5. A et B peuvent travailler simultanément sur des discussions différentes. Pour reprendre la même discussion dans B, utilisez **File → Quit** dans A, puis rouvrez la discussion dans B. Arrêter le tour ou cliquer sur × peut conserver le verrou d’écriture de A. Relancer l’organisation ferme aussi les deux clients, avant de rouvrir le compte souhaité. Une génération encore en cours n’est pas transférée.

![Comptes fictifs](images/panel-fr.png)

![Confirmation](images/history-fr.png)

L’historique est regroupé, sans copie complète par compte. La dernière opération conserve une sauvegarde des bases et les doublons remplacés ; une organisation ultérieure réussie supprime les anciennes sauvegardes identifiées par le programme. Les connexions restent distinctes. Les projets locaux sont vérifiés pendant l’organisation ; les fenêtres ouvertes peuvent nécessiter une réouverture de la discussion.

Un conflit ou une source manquante interrompt l’opération et conserve les originaux et informations de récupération. Si une récupération est demandée, gardez les clients fermés et relancez l’organisation. Décochez le partage pour démarrer un historique indépendant dans les comptes supplémentaires ; l’historique commun reste dans le compte par défaut. Utilisez ensuite la version actuelle du switcher.

## Installation, comptes et chemin du client

La version portable s’exécute après extraction du ZIP ; conservez le fichier de configuration à côté de l’EXE. Le MSI installe pour l’utilisateur Windows actuel et crée des raccourcis sur le bureau et dans le menu Démarrer. Le démarrage avec Windows est facultatif et désactivé initialement ; il ouvre seulement l’icône du switcher. Quittez l’ancien switcher avant une mise à jour.

Une seule installation complète du client officiel compatible suffit. Ajoutez chaque compte, nommez-le, puis connectez-vous dans sa fenêtre officielle. Garder les applications ouvertes permet plusieurs comptes en parallèle ; sélectionner un compte déjà actif restaure sa fenêtre. Les deux boutons de souris ouvrent le même panneau de notification.

Attendez la fin des tâches importantes, puis choisissez **Fermer tous les GPT** à côté de **Ouvrir ChatGPT**. Le bouton ferme immédiatement les clients officiels ChatGPT/Codex vérifiés et leurs processus auxiliaires vérifiés dans la session Windows en cours. Les tâches en cours sont interrompues. Le switcher reste ouvert.

Le premier chemin détecté est enregistré. Vous pouvez sélectionner l’exécutable officiel ou un raccourci compatible. **Après une mise à jour ou un déplacement, utilisez Détection automatique puis Enregistrer si le client ne s’ouvre plus.**

## Quotas et langues

L’actualisation affiche l’abonnement, les limites Work/Codex et leurs réinitialisations renvoyés par l’outil officiel, sans couvrir toutes les fonctionnalités ChatGPT. Lancer l’EXE actualise les données ; ouvrir le panneau de notification ne le fait pas. Intervalles : **5, 10 ou 30 minutes ; 1 ou 2 heures ; Jamais**. L’heure en bas à droite correspond à la dernière requête réussie et reste inchangée en cas d’échec ou de données en cache.

L’anglais est initialement sélectionné. Le chinois simplifié, le chinois traditionnel, le français et le japonais sont disponibles. Le nom de l’auteur est un texte simple ; les boutons Projet et Signaler ouvrent les pages correspondantes.

[English](USAGE.md) · [简体中文](README.zh-Hans.md) · [繁體中文](README.zh-Hant.md) · [Français](README.fr.md) · [日本語](README.ja.md)

Si une mise à jour remplace le dossier du client officiel enregistré compatible, le switcher vérifie la nouvelle installation de la même famille et mémorise son chemin. Un chemin inchangé ne bloque plus l’enregistrement de la langue ou de l’intervalle d’actualisation. Tout nouveau chemin reste vérifié. En cas d’échec, utilisez **Détection automatique → Enregistrer**.

Le MSI conserve une copie locale du paquet d’origine correspondant pour les réparations. Si Windows demande un ancien MSI, choisissez le fichier `.msi` d’origine de cette version, pas un dossier ni un paquet plus récent. Lancez le nouvel installateur pour mettre à niveau et conservez le cache Windows Installer. Le panneau reste visible pendant l’organisation et utilisable après une réussite ou un échec. Si le démarrage indépendant est bloqué, le panneau explique pourquoi la fermeture des clients est suspendue ; l’ouverture en parallèle reste disponible.

La réparation et la désinstallation MSI utilisent un module intégré au paquet, même si l’EXE installé est absent. Le paquet source conservé est supprimé après une désinstallation réussie.

## Récupération et désinstallation

Si les paramètres d’origine sont inaccessibles, le panneau s’ouvre en mode de récupération. Cliquez sur l’avis pour connaître la cause. Si possible, un espace privé indépendant permet d’ajouter des comptes et de se reconnecter ; son historique est indépendant et l’organisation est désactivée. Corrigez l’accès puis redémarrez la version actuelle. Le mode administrateur ne corrige pas un format de paramètres incompatible.

Si **Réparer les accès** s’affiche, choisissez cette option pour retirer l’accès en lecture supplémentaire du groupe du bac à sable Codex et recharger vos comptes d’origine dans le panneau actuel. Cette réparation fonctionne hors ligne.

Pour le MSI, utilisez **Démarrer → Uninstall GPT Switcher**, ou **Paramètres Windows → Applications → GPT Switcher → Désinstaller**. La désinstallation ferme le switcher et retire ses fichiers, guides, raccourcis et entrée de démarrage. Attendez la fin d’une organisation avant de désinstaller. Le client officiel, les connexions et l’historique de travail sont conservés. Pour la version portable, quittez le programme et supprimez son dossier.

## Mises à jour et compatibilité

Le MSI ferme l’ancien switcher avant de remplacer les fichiers et décrit les étapes de maintenance, sans fermer les comptes officiels. Terminez une organisation d’historique avant de relancer l’installation. Le nouvel EXE vérifie la version active avant de lui transmettre une ouverture. Les raccourcis ordinaires du Bureau et du menu Démarrer visant d’anciennes copies vérifiées sont redirigés vers l’installation. Un ancien EXE téléchargé reste une ancienne version : utilisez le raccourci installé.

La maintenance silencieuse conserve le choix de démarrage automatique. La désinstallation retire le programme installé, les guides, l’inscription MSI, les valeurs de registre de l’application, ses raccourcis ordinaires et sa propre entrée de démarrage. Les commandes personnalisées d’autres copies, le client officiel, les connexions et l’historique de travail sont conservés.

Chaque PC nécessite Windows 10/11, .NET Framework 4.8 et un client officiel complet pris en charge avec son outil auxiliaire ; configurez et connectez les comptes séparément. Le bouton Vérifier contrôle le client, le lancement de l’outil et les liens de dossiers locaux. L’organisation vérifie ces points avant de fermer les clients ; un échec laisse la sélection des comptes disponible. Après une mise à jour officielle, utilisez Détection automatique puis enregistrez. Les quotas dépendent du compte, des interfaces officielles et du réseau ; le verrou d’écriture par conversation reste applicable. Les autres versions et architectures nécessitent une validation et les mises à jour officielles peuvent changer la compatibilité. Cette version n’a pas été entièrement testée avec une connexion réelle sur un deuxième PC physique.

## Changement de dossiers et désinstallation

Chaque PC détecte son installation officielle. Un lecteur ou dossier utilisateur différent convient si le client complet sélectionné passe la vérification ; un raccourci pris en charge peut aussi être choisi. Après un déplacement ou une mise à jour, utilisez **Comptes et paramètres → Détection automatique → Enregistrer**, ou sélectionnez le nouvel exécutable officiel. Les fichiers de travail ne sont pas déplacés.

Conservez les dossiers d’historique partagé à leur emplacement. Une source déplacée ou indisponible bloque l’ouverture partagée et l’organisation avec une indication, sans créer un historique vide de remplacement. Rétablissez son emplacement avant de réessayer. Actualisez l’entrée locale d’un projet déplacé. Quittez les anciens clients d’une autre installation avant les modifications hors ligne ; le panneau et l’ouverture en parallèle restent accessibles.

La désinstallation retire seulement les fichiers, inscriptions d’installation, raccourcis et démarrage de GPT Switcher. Elle ne ferme ni ne retire le client officiel, connexions, projets, historiques, sauvegardes ou liens de dossiers partagés existants. La maintenance avec interface simple, réduite ou silencieuse conserve le choix de démarrage du switcher.

L’installation ferme uniquement le switcher avec son mécanisme dédié, sans demander à Windows Restart Manager de fermer ou relancer d’autres applications. Si un autre processus verrouille le programme installé, libérez ce fichier puis réessayez.

## Réparer ou désinstaller

Si l’ancien programme ne propose que Install / repair, installez d’abord la version actuelle. Actualisez la liste de Geek ou des applications installées de Windows, choisissez **GPT Switcher → Désinstaller**, puis confirmez **Uninstall**. La commande enregistrée ouvre maintenant directement la suppression.

Vous pouvez aussi rouvrir le **MSI de la version installée** : il propose **Reinstall**, **Repair**, **Uninstall** et **Cancel**. Repair restaure les fichiers manquants. Uninstall affiche une confirmation, une progression de suppression et une page de fin dédiée. Cancel conserve l’installation. Le menu Démarrer propose aussi **Uninstall GPT Switcher**. Pour la version portable, quittez-la puis supprimez son dossier de programme.

Tous les accès retirent seulement le programme, les guides, raccourcis et inscriptions propres au switcher. Le client officiel, les connexions, projets, historiques, sauvegardes et liens de dossiers partagés restent en place. Attendez la fin d’une organisation d’historique avant de désinstaller.

## Installation interrompue et icônes absentes

Windows peut conserver un enregistrement après une installation interrompue. Rouvrez le MSI de cette version et choisissez **Reinstall** pour restaurer le programme et les raccourcis du Bureau / menu Démarrer. **Repair** actualise aussi le cache et les raccourcis. Un enregistrement ne prouve pas que les fichiers sont complets.

Le nom du MSI contient désormais sa version. Si Windows demande un ancien original, sélectionnez exactement ce paquet, pas une version plus récente. Choisissez le fichier `.msi` lui-même ; un dossier n’est pas un paquet. L’original correspondant est conservé localement et enregistré comme source prioritaire.

## Fermeture des clients et outils auxiliaires

Le client officiel peut lancer son outil Codex depuis un cache distinct. La version 0.6.24 l’inclut dans **Tout fermer puis ouvrir** et **Fermer et organiser** si son contenu correspond exactement à l’outil fourni et vérifié. Un dossier différent ne bloque plus à lui seul la fermeture. Les exécutables non vérifiables et les clients dont Windows refuse l’accès bloquent toujours les modifications hors ligne avec une explication. La fermeture est confirmée avant l’organisation ou l’ouverture du compte suivant.

La progression de fermeture et les avertissements utilisent la langue choisie. Survolez un message abrégé pour lire l’explication complète avec retour à la ligne.
