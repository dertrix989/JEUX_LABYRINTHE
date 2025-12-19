using System;
using OpenGLDotNet;

/*
 * Exemple de base d'une application OPENGL. Cet exemple est destiné au SIO 1B CCI de Nîmes. 
 * 
 * C'est une base pour développer un ensemble de projets - session 2025 (.Net 9.0)
 */

namespace JEUX_LABYRINTHE
{
    partial class Program
    {

        // Vous pouvez mettre vos variables globales ici
        // Vous pouvez mettre vos fonctions (méthodes statiques) ici


        static uint Id_Texture_1; // Exemple : cet id contiendra l'identificateur d'une texture

        static double Angle_Sprite = 0; // Exemple : Cette variable contiendra l'angle de rotation d'un sprite

        //==========================================================
        // Cette fonction est invoquée qu'une seule fois avant que le moteur OpenGl travaille.
        // Elle est utile pour initialiser des éléments globaux à l'application.
        static void Initialisation_Animation()
        {
            OUTILS.Active_Reflexion(); // Remarque : Peut être desactivé pour augmenter les performances pour des GPU faibles

            Id_Texture_1 = OUTILS.Charge_Texture(@"Textures\Metal_B.png"); // chargement en mémoire de la texture (avec transparence)
        }


        //==========================================================
        // Cette fonction est invoquée par le Moteur de manière périodique
        // pour Afficher une Frame.
        // L'écran est d'abord effacé avant l'invocation de cette focntion.
        // Le repère est au centre de l'écran (0,0,0)
        static void Afficher_Ma_Scene()
        {
            // c'est ici que vous pouvez coder l'affichage d'une frame

            // Rappel : en début de cette fonction, le repère est en 0,0,0 qui est le centre de l'écran

            //EXEMPLE :

            FG.SolidSphere(2, 40, 40); // Demande d'affichage d'une sphere de rayon 2 et de finesse 40 40 (grande valeur => grande précision d'affichage mais grande consomation gpu)
            GL.Translated(5, 0, 0);    // Deplacer le repère de manière relative de (5,0,0)

            GL.Color3d(0.4, 0.2, 0.7); // Choix de la couleur 40% de rouge, 20% de vert, 70% bleu pour les objets qui suivent
            FG.SolidTorus(0.25, 1, 60, 60); // Demande d'affichage d'un tore rayon 1, de section 0.25 et de finesse 60 60. 
                                            // Puisque le repère à changé, ce tore s'affichera à 5 à droite en X de la sphère

            GL.Color3d(0.2, 0.8, 0.7); // Choix de la couleur 20% de rouge, 80% de vert, 70% bleu pour les objets qui suivent

            OUTILS.Affiche_Chaine("Voici un texte ...", -10, 10, 0); // Demande d'affichage d'un texte aux coordonnées (-10,10).
                                                                     // ATTENTION, ces coordonnées sont relatives au repère. Ici le texte sera positionné en -10,10 par rapport au tore.
                                                                     // Ce texte est affecté par le changement de couleur



            OUTILS.Reinitialise_Repere(); // repositionne le repere au centre de l'écran. Le (0,0,0) est devant nous. (Nous sommes par défaut en 0,0,20) et nous regardons -Infini en Z

            OUTILS.Affiche_Sprite(Id_Texture_1, -8, 0, 0, 7, 7); // Afficher la texture chargée en (-8,0)  avec une taille de 7x7
                                                                 // ATTENTION, ces coordonnées sont relatives au repère.
                                                                 // Ici le sprite sera positionné en (-8,0) car le repère a été réinitialisé à la position centrale
                                                                 // La rotation autour de Z est ici de 0°



            OUTILS.Affiche_Sprite(Id_Texture_1, 10, 8, Angle_Sprite, 5, 5);  // Afficher la texture chargée en (10,8),  avec une taille de 7x7. La rotation est indiquée

            Angle_Sprite += 0.9; // A chaque Frame, la rotation est augmentée de 0.9°
            Angle_Sprite %= 360.0; // Afin de contraindre la valeur de la rotation entre 0 et 360° 

            GL.Color3d(1, 1, 1);// Choix de la couleur blanche pour les objets qui suivent
                                // Cette couleur est concervée jusqu'à la prochaine Frame. Ainsi, la sphère qui est affichée au début de la fonction, sera Blanche
        }


        //=========================================================
        // Cette fonction est invoquée en boucle par openGl.
        // Elle peut être utilisée pour modifier des variables globales utilisée
        // dans "Afficher_Ma_Scene"
        static void Animation_Scene()
        {

            //fortement recommandé
            FG.PostRedisplay(); // Pour demander de réafficher une Frame afin de tenir compte des modifications
        }

        //======================================================================
        // Cette fonction est invoquée par OpenGl lorsqu'on appuie sur
        // une touche spéciale (flèches, Fx, ...).
        //
        // P_Touche contient le code de la touche,
        // P_X et P_Y contiennent les coordonnées de la souris quand on appuie sur une touche
        static void Gestion_Touches_Speciales(int P_Touche, int P_X, int P_Y)
        {
            if (P_Touche == FG.GLUT_KEY_F1) FG.FullScreen();       // Basculer en plein écran. La résolution est celle du système
            if (P_Touche == FG.GLUT_KEY_F2) FG.LeaveFullScreen();  // retourner en mode fenêtre. La résolution est 800x600


            //fortement recommandé
            FG.PostRedisplay(); // Pour demander de réafficher une Frame afin de tenir compte des modifications
        }

        //======================================================================
        // Cette fonction est invoquée par OpenGl lorsqu'on relache
        // une touche spéciale (flèches, Fx, ...).
        //
        // P_Touche contient le code de la touche,
        // P_X et P_Y contiennent les coordonnées de la souris quand on relache sur une touche
        static void Gestion_Touches_Speciales_Relachees(int P_Touche, int P_X, int P_Y)
        {

            // FG.PostRedisplay(); // Pour demander de réafficher une Frame afin de tenir compte des modifications
        }

        //======================================================================
        // Cette fonction est invoquée par OpenGl lorsqu'on appuie
        // sur une touche normale (A,Z,E, ...)
        //
        // P_Touche contient le code de la touche,
        // P_X et P_Y contiennent les coordonnées de la souris quand on appuie sur une touche
        static void Gestion_Clavier(byte P_Touche, int P_X, int P_Y)
        {

            if (P_Touche == 27) FG.LeaveMainLoop(); // 27 est le code de la touche "Echap"
                                                    // LeaveMainLoop() permet de sortir de la boucle d'analyse des events et d'affichage.
                                                    // On retourne dans le Main() puis le programme se termine.


            //fortement recommandé
            FG.PostRedisplay(); // Pour demander de réafficher une Frame afin de tenir compte des modifications
        }

        //======================================================================
        // Cette fonction est invoquée par OpenGl lorsqu'on relache
        // une touche normale (A,Z,E, ...).
        //
        // P_Touche contient le code de la touche,
        // P_X et P_Y contiennent les coordonnées de la souris quand on relache sur une touche
        static void Gestion_Clavier_Relache(byte P_Touche, int P_X, int P_Y)
        {


            // FG.PostRedisplay(); // Pour demander de réafficher une Frame afin de tenir compte des modifications
        }

        //==================================================================================
        // Cette fonction est invoquée par OpenGl lorsqu'on appuie
        // sur un bouton de la souris.
        //
        // P_Bouton contient le code du bouton (gauche ou droite),
        // P_Etat son etat,
        // les coordonnées de la souris quand on appuie sur un bouton sont dans P_X et P_Y

        static void Gestion_Bouton_Souris(int P_Bouton, int P_Etat, int P_X, int P_Y)
        {

            //fortement recommandé
            FG.PostRedisplay(); // Pour demander de réafficher une Frame afin de tenir compte des modifications
        }

        //====================================================================
        // Cette fonction est invoquée par OpenGl lorsqu'on tourne
        // la molette de la souris.
        //
        // P_Molette contient le code de la molette,
        // P_Sens son sens de rotation,
        // Les coordonnées de la souris quand on tourne la molette sont dans P_X et P_Y

        static void Gestion_Molette(int P_Molette, int P_Sens, int P_X, int P_Y)
        {

            //  FG.PostRedisplay(); // Pour demander de réafficher une Frame afin de tenir compte des modifications
        }

        //====================================================================
        // Cette fonction est invoquée par OpenGl lorsqu'on bouge la souris
        // sans appuyer sur un bouton.
        // Les coordonnées de la souris ont dans P_X et P_Y
        static void Gestion_Souris_Libre(int P_X, int P_Y)
        {

            // FG.PostRedisplay(); // Pour demander de réafficher une Frame afin de tenir compte des modifications
        }


        //====================================================================
        // Cette fonction est invoquée par OpenGl lorsqu'on bouge la souris
        // tout en appuyant sur un bouton.
        // Les coordonnées de la souris ont dans P_X et P_Y
        static void Gestion_Souris_Clique(int P_X, int P_Y)
        {

            // FG.PostRedisplay(); // Pour demander de réafficher une Frame afin de tenir compte des modifications
        }
    }
}
