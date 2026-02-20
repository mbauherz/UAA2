# Test Uaa

## Intro

J'ai choisi la clean architecture car elle m'a parue plus simple étant donné qu'on la vue durant la formation

## Couches

### Modele

Dans la couche modèle, j'ai opté pour un esul modele que représente l'inscription abonnement d'un utilisateur avec son adresse mail, l'id, et 3 booleens représentant s'ils sont veulent avoir les infos proposées par le client

### ApplicationCore

J'ai opté pour des services simples et demandé par le client à savoir s'abonner ou se désabonner avec également une Methode GetByMail qui me permet de savoir si l'utilisateur existe pour les fonctionnalités demandées.

Je suis passé par des interfaces pour l'injection de dépendances(guide de code, modularité)

### Infrastructure
Dans l'infrascture j'ai traduit les besoins métier via une configuration personnalisée.


### Presentation
Dans cette couche, j'ai créer les controllers qui permettent de s'abonner ou se désabonner. 

Etant donné que la route permettant de créer une inscription n'a pas fonctionné, je ne savais pas tester les autres.

Pour débugger, j'ai installé scalar. 

L'idée étant le EndPoint Post pour s'abonner. Si une inscription existe avec son adresse mail, celle-ci sera ecrasée par la nouvelle. 
cela repond à la demande client (Idempotence).

Lorsque l'utilisateur souhaite se désabonner, son inscription est supprimée en DB comme demandé par le client(Droit à l'oubli)

Le EndPoint HTTPGet par mail permet de réaliser si l'utilisateur existe et d'adapter en conséquence

Les formats d'emails sont validé dans plusieurs niveaux.


### Note

Je n'ai pas implémenté le systeme de notifications.
