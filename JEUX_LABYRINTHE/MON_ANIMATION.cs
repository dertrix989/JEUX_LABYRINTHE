using System;
using OpenGLDotNet;
using JLV.LIBGRAPH;

/*
 * Exemple de base d'une application OPENGL. Cet exemple est destiné au SIO 1B CCI de Nîmes. 
 * 
 * C'est une base pour développer un ensemble de projets - session 2025 (.Net 9.0)
 */

namespace JEUX_LABYRINTHE
{
    partial class Program
    {
        static uint id_texture_block;
        static uint id_texture_sol;
        static uint id_texture_perso;

        static int[,] Grille_Labyrinthe;
        static int Largeur_block;
        static int Hauteur_block;

        static uint Couleur_Noire  = 0xFF000000;
        static uint Couleur_Blanche = 0xFFFFFFFF;

        static bool Vers_Droite = false;
        static bool Vers_Gauche = false;
        static bool Vers_Haut = false;
        static bool Vers_Bas = false;


        static double Decalage_X;
        static double Decalage_Y;
        static double Vitesse_X;
        static double Vitesse_Y; 

        static int col_joueur;
        static int ligne_joueur;

        static double X;
        static double Y;

        static void Charger_Texture()
        {   
            // permert le chargement de toutes les divers textures présentes dans mon jeux.
            id_texture_block = OUTILS.Charge_Texture(@"TEXTURES/lave_block.png");
            id_texture_sol = OUTILS.Charge_Texture(@"TEXTURES/sol.png");
            id_texture_perso = OUTILS.Charge_Texture(@"TEXTURES/perso.png");


        }

        static void Creation_Grille()
        {
            int[,]Map_Image = IMAGE.BMP_Vers_Grille(@"CARTE/carte.bmp");

            Grille_Labyrinthe = new int[Map_Image.GetLength(0), Map_Image.GetLength(1)];

            for (int ligne = 0; ligne < Grille_Labyrinthe.GetLength(1); ligne++)
            {
                for (int col = 0; col < Grille_Labyrinthe.GetLength(0); col++)
                {
                    if ((uint)Map_Image[col, ligne] == Couleur_Noire)
                    {
                        Grille_Labyrinthe[col, ligne] = 1;
                    }

                    if ((uint)Map_Image[col, ligne] == Couleur_Blanche)
                    {
                        Grille_Labyrinthe[col, ligne] = 0;
                    }

                }
            }
        }

        static void Ajouter_Block()
        {
            double Y;
            double X;

            Y = 0;  
            for (int ligne = 0; ligne < Grille_Labyrinthe.GetLength(1); ligne++)
            {
                X = 0;
                for (int col = 0; col < Grille_Labyrinthe.GetLength(0); col++)
                {
                    if (Grille_Labyrinthe[col, ligne] == 1)
                    {
                        OUTILS.Affiche_Sprite(id_texture_block, X, Y, 0, 1, 1);
                    }
                    if (Grille_Labyrinthe[col, ligne] == 0)
                    {
                        OUTILS.Affiche_Sprite(id_texture_sol, X, Y, 0, 1, 1);
                    }
                    X += 1;


                }
                Y-=1;
            }
        }

        static void Afficher_Joueur()
        {
            X = col_joueur  + Decalage_X;
            Y = -(ligne_joueur) + Decalage_Y;

            OUTILS.Affiche_Sprite(id_texture_perso, X, Y, 0, 1, 1);

        }

        static void Deplacer_Droite()
        {   
            if (Grille_Labyrinthe[col_joueur + 1, ligne_joueur] == 0)
            {
                Decalage_X += Vitesse_X;

                if (Decalage_X >= 1)
                {
                    Decalage_X = 0;
                    col_joueur += 1;
                    
                }
            }


        }

        static void Deplacer_Gauche()
        {
            if (Grille_Labyrinthe[col_joueur - 1, ligne_joueur] == 0)
            {
                Decalage_X -= Vitesse_X;

                if (Decalage_X <= -1)
                {   
                    
                    Decalage_X = 0;
                    col_joueur -= 1;
                }
            }
        }

        static void Deplacer_Bas()
        {
            if (Grille_Labyrinthe[col_joueur, ligne_joueur + 1] == 0)
            {
                Decalage_Y -= Vitesse_Y;

                if (Decalage_Y <= -1)
                {
                    Decalage_Y = 0;
                    ligne_joueur += 1;
                }
            }
        }

        static void Deplacer_Haut()
        {
            if (Grille_Labyrinthe[col_joueur, ligne_joueur - 1] == 0)
                Decalage_Y += Vitesse_Y;

            if (Decalage_Y >= 1)
                {   
                    Decalage_Y = 0;
                    ligne_joueur -= 1;
                }

        }

        static void Afficher_Debug()
        {
            for (int ligne = 0; ligne < Grille_Labyrinthe.GetLength(1); ligne++)
            {
                for (int col = 0; col < Grille_Labyrinthe.GetLength(0); col++)
                {
                    Console.Write(Grille_Labyrinthe[col, ligne]);
                }
                Console.WriteLine();
            }
            Console.WriteLine();
            Console.WriteLine();
        }
        static void Initialisation_Animation()
        {
            Charger_Texture();
            Creation_Grille();

            col_joueur = 1;
            ligne_joueur = 1;

            Vitesse_X = 0.03;
            Vitesse_Y = 0.03;

            Decalage_X = 0.0;
            Decalage_Y = 0.0;



        }


        //==========================================================
        // Cette fonction est invoquée par le Moteur de manière périodique
        // pour Afficher une Frame.
        // L'écran est d'abord effacé avant l'invocation de cette focntion.
        // Le repère est au centre de l'écran (0,0,0)
        static void Afficher_Ma_Scene()
        {
            GL.Translated(-14.5, 9.5, 0);
            Ajouter_Block();  
            Afficher_Joueur();

            if (Vers_Droite == true)
            {
                Deplacer_Droite();
            }

            if (Vers_Gauche == true)
            {
                Deplacer_Gauche();
            }

            if (Vers_Bas == true)
            {
                Deplacer_Bas();
            }

            if (Vers_Haut == true)
            {
                Deplacer_Haut();
            }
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
            if (P_Touche == 'D')
            {
                Vers_Droite = true;
            }                                         // On retourne dans le Main() puis le programme se termine.
            
            if (P_Touche == 'Q')
            {
                Vers_Gauche = true;
            }

            if (P_Touche == 'S')
            {
                Vers_Bas = true;
            }

            if (P_Touche == 'Z')
            {
                Vers_Haut = true;
            }

            if (P_Touche == 'A')
            {
                Afficher_Debug();
            }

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
            if (P_Touche == 'D')
            {
                Vers_Droite = false;
            }

            if (P_Touche == 'Q') {

                Vers_Gauche = false;
            }

            if (P_Touche == 'S')
            {
                Vers_Bas = false;
            }

            if (P_Touche == 'Z')
            {
                Vers_Haut = false; 
            }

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
