using System;
using OpenGLDotNet;
using JLV.LIBGRAPH;
using System.Net.Sockets;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.InteropServices.Marshalling;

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
        static uint id_texture_block2;

        static uint id_texture_sol;
        static uint id_texture_perso1;
        static uint id_texture_perso1V2;
        static uint id_texture_perso1_Inversé;
        static uint id_texture_perso2;
        static uint id_texture_perso2_Inversé;
        static uint id_texture_enemie_mort;

        static uint id_texture_tire2;
        static uint id_texture_tire2_Inversé;
        static uint id_texture_enemie;
        static uint id_texture_enemieV2;
        static uint id_texture_enemie_Inversé;

        static uint id_texture_tire_enemie;
        static uint id_texture_tire_enemie_inversé;

        static uint id_texture_piece;

        static int[,] Grille_Labyrinthe;
        static int[,] Grille_Perso_Inversé;

        static uint Couleur_Noire  = 0xFF000000;
        static uint Couleur_Maron = 0xFF180000;
        static uint Couleur_Blanche = 0xFFFFFFFF;
        static uint Couleur_Postion_Depart = 0xFF101863;
        static uint Couleur_Piece = 0xFFADA600;
        static uint Couleur_Zone_Bloquée = 0xFF08AE00;
        static uint Couleur_Zone_Enemie_Non_Autorisé = 0xFF840C94;

        static double Decalage_X;
        static double Decalage_Y;
        static double Vitesse_X;
        static double Vitesse_Y; 

        static int col_joueur;
        static int ligne_joueur;

        static double X;
        static double Y;

        static bool Vers_Droite;
        static bool Vers_Gauche;
        static bool Vers_Haut;
        static bool Vers_Bas;



        static Random Generateur = new Random();

        static int col_depart_random;
        static int ligne_depart_random;

        static int col_piece_random;
        static int ligne_piece_random;

        static double Largeur_Piece = 0;
        static double Hauteur_Piece = 0;

        static bool Mouvement_Piece = true;

        static bool Position_Gauche = false;
        static bool Position_Droite = false;

        static bool Detection_tire = false;

        static uint Couleur_Enemie = 0xFFEF2421;

        static int col_enemie_random;
        static int ligne_enemie_random;
        static int ligne_Cible;

        static int nb_pieces_restantes = 20;

        static Stopwatch Chrono_Tire = new Stopwatch();

        static int[,] Map_Image;


        static void Charger_Texture()
        {   
            // permert le chargement de toutes les divers textures présentes dans mon jeux.
            id_texture_block = OUTILS.Charge_Texture(@"TEXTURES/block_Arbre.png");
            id_texture_block2 = OUTILS.Charge_Texture(@"TEXTURES/block_Arbre_2.png");
            id_texture_sol = OUTILS.Charge_Texture(@"TEXTURES/sol.png");

            id_texture_perso1 = OUTILS.Charge_Texture(@"TEXTURES/perso1.png");
            id_texture_perso1V2 = OUTILS.Charge_Texture(@"TEXTURES/perso1.png");
            id_texture_perso1_Inversé = OUTILS.Charge_Texture(@"TEXTURES/perso1_inversé.png");
            id_texture_perso2 = OUTILS.Charge_Texture(@"TEXTURES/perso2.png");
            id_texture_piece = OUTILS.Charge_Texture(@"TEXTURES/piece.png");
            id_texture_perso2_Inversé = OUTILS.Charge_Texture(@"TEXTURES/perso2_Inversé.png");

            id_texture_tire2 = OUTILS.Charge_Texture(@"TEXTURES/tire2.png");

            id_texture_tire2_Inversé = OUTILS.Charge_Texture(@"TEXTURES/tire2_Inversé.png");

            id_texture_enemie = OUTILS.Charge_Texture(@"TEXTURES/enemie.png");
            id_texture_enemieV2 = OUTILS.Charge_Texture(@"TEXTURES/enemie.png");
            id_texture_enemie_Inversé = OUTILS.Charge_Texture(@"TEXTURES/enemie_Inversé.png");
            id_texture_enemie_mort = OUTILS.Charge_Texture(@"TEXTURES/enemie_mort.png");

            id_texture_tire_enemie = OUTILS.Charge_Texture(@"TEXTURES/tire_enemie.png");
            id_texture_tire_enemie_inversé = OUTILS.Charge_Texture(@"TEXTURES/tire_enemie_Inversé.png");


        }

        static void Creation_Grille()
        {
            Map_Image = IMAGE.BMP_Vers_Grille(@"CARTE/carte.bmp");

            Grille_Labyrinthe = new int[Map_Image.GetLength(0), Map_Image.GetLength(1)];

            for (int ligne = 0; ligne < Grille_Labyrinthe.GetLength(1); ligne++)
            {
                for (int col = 0; col < Grille_Labyrinthe.GetLength(0); col++)
                {
                    if ((uint)Map_Image[col, ligne] == Couleur_Noire)
                    {
                        Grille_Labyrinthe[col, ligne] = 1;
                    }

                    if ((uint)Map_Image[col, ligne] == Couleur_Maron)
                    {
                        Grille_Labyrinthe[col, ligne] = 11;
                    }

                    if ((uint)Map_Image[col, ligne] == Couleur_Blanche)
                    {
                        Grille_Labyrinthe[col, ligne] = 0;
                    }


                    if ((uint)Map_Image[col, ligne] == Couleur_Postion_Depart)
                    {
                        Grille_Labyrinthe[col, ligne] = 2;
                    }

                    if ((uint)Map_Image[col, ligne] == Couleur_Piece)
                    {
                        Grille_Labyrinthe[col, ligne] = 3;
                    }

                    if ((uint)Map_Image[col, ligne] == Couleur_Zone_Bloquée)
                    {
                        Grille_Labyrinthe[col, ligne] = -1;
                    }


                    if ((uint)Map_Image[col, ligne] == Couleur_Enemie)
                    {
                        Grille_Labyrinthe[col, ligne] = 9;
                    }


                    if ((uint)Map_Image[col, ligne] == Couleur_Zone_Enemie_Non_Autorisé)
                    {
                        Grille_Labyrinthe[col, ligne] = 99;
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
                        OUTILS.Affiche_Sprite(id_texture_sol, X, Y, 0, 1, 1);
                        OUTILS.Affiche_Sprite(id_texture_block, X, Y, 0, 1, 1);
                    }

                    if (Grille_Labyrinthe[col, ligne] == 11)
                    {
                        OUTILS.Affiche_Sprite(id_texture_sol, X, Y, 0, 1, 1);
                        OUTILS.Affiche_Sprite(id_texture_block2, X, Y, 0, 1, 1);
                    }

                    if (Grille_Labyrinthe[col, ligne] == 0)
                    {
                        OUTILS.Affiche_Sprite(id_texture_sol, X, Y, 0, 1, 1);
                    }

                    if (Grille_Labyrinthe[col, ligne] == 2)
                    {
                        OUTILS.Affiche_Sprite(id_texture_sol, X, Y, 0, 1, 1);
                    }

                    if (Grille_Labyrinthe[col, ligne] == 3)
                    {
                        OUTILS.Affiche_Sprite(id_texture_sol, X, Y, 0, 1, 1);
                        OUTILS.Affiche_Sprite(id_texture_piece, X, Y, 0, Largeur_Piece, Hauteur_Piece);
                    }

                    if (Grille_Labyrinthe[col, ligne] == -1)
                    {
                        OUTILS.Affiche_Sprite(id_texture_sol, X, Y, 0, 1, 1);
                    }

                    if (Grille_Labyrinthe[col, ligne] == 9)
                    {
                        OUTILS.Affiche_Sprite(id_texture_sol, X, Y, 0, 1, 1);
                        OUTILS.Affiche_Sprite(id_texture_enemie, X, Y, 0, 1, 1);
                    }

                    if (Grille_Labyrinthe[col, ligne] == 10)
                    {
                        OUTILS.Affiche_Sprite(id_texture_sol, X, Y, 0, 1, 1);
                        OUTILS.Affiche_Sprite(id_texture_enemie_Inversé, X, Y, 0, 1, 1);
                    }

                    if (Grille_Labyrinthe[col, ligne] == 12)
                    {
                        OUTILS.Affiche_Sprite(id_texture_sol, X, Y, 0, 1, 1);
                        OUTILS.Affiche_Sprite(id_texture_enemie_mort, X, Y, 0, 1, 1);
                    }

                    if (Grille_Labyrinthe[col, ligne] == 13)
                    {
                        OUTILS.Affiche_Sprite(id_texture_sol, X, Y, 0, 1, 1);
                        OUTILS.Affiche_Sprite(id_texture_perso1, X, Y, 0, 1, 1);
                        OUTILS.Affiche_Sprite(id_texture_tire_enemie_inversé, X, Y, 0, 0.8, 0.8);

                    }

                    if (Grille_Labyrinthe[col, ligne] == 14)
                    {   
                        OUTILS.Affiche_Sprite(id_texture_sol, X, Y, 0, 1, 1);
                        OUTILS.Affiche_Sprite(id_texture_tire_enemie_inversé, X, Y, 0, 0.8, 0.8);
                    }

                    if (Grille_Labyrinthe[col, ligne] == 99)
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
            OUTILS.Affiche_Sprite(id_texture_perso1, X, Y, 0, 1, 1);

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


        static void Deplacer_Droite()
        {   
            
            if (Grille_Labyrinthe[col_joueur + 1, ligne_joueur] == 0 || Grille_Labyrinthe[col_joueur + 1, ligne_joueur ] == 2
                || Grille_Labyrinthe[col_joueur + 1, ligne_joueur] == 3 || Grille_Labyrinthe[col_joueur + 1, ligne_joueur] == 12
                || Grille_Labyrinthe[col_joueur + 1, ligne_joueur] == 99)
            {             
                Decalage_X += Vitesse_X;

                if (Decalage_X > 1)
                {   

                    Decalage_X = 0;
                    col_joueur += 1;
                }

              
            }
        }

        static void Deplacer_Gauche()
        {
            if (Grille_Labyrinthe[col_joueur -1, ligne_joueur] == 0 || Grille_Labyrinthe[col_joueur - 1, ligne_joueur] == 2
                || Grille_Labyrinthe[col_joueur - 1, ligne_joueur] == 3 || Grille_Labyrinthe[col_joueur - 1, ligne_joueur] == 12
                || Grille_Labyrinthe[col_joueur - 1, ligne_joueur] == 99)
            {
                Decalage_X -= Vitesse_X;

                if (Decalage_X < -1)
                {
                    Decalage_X = 0;
                    col_joueur -= 1;
                }

            }
        }

        static void Deplacer_Haut()
        {
            if (Grille_Labyrinthe[col_joueur, ligne_joueur - 1] == 0 || Grille_Labyrinthe[col_joueur, ligne_joueur - 1] == 2
                || Grille_Labyrinthe[col_joueur, ligne_joueur - 1] == 3 || Grille_Labyrinthe[col_joueur, ligne_joueur - 1] == 12
                || Grille_Labyrinthe[col_joueur, ligne_joueur - 1] == 99)
            {
                Decalage_Y+= Vitesse_Y;


                if (Decalage_Y > 1)
                {
                    Decalage_Y = 0;
                    ligne_joueur -= 1;
                    ligne_enemie_random -= 1;
                }
            }
        }

        static void Deplacer_Bas()
        {
            if (Grille_Labyrinthe[col_joueur, ligne_joueur + 1] == 0 || Grille_Labyrinthe[col_joueur, ligne_joueur + 1] == 2
                || Grille_Labyrinthe[col_joueur, ligne_joueur + 1] == 3 || Grille_Labyrinthe[col_joueur, ligne_joueur + 1] == 12
                || Grille_Labyrinthe[col_joueur, ligne_joueur + 1] == 99)
            {
                Decalage_Y -= Vitesse_Y;

                if (Decalage_Y < -1)
                {
                    Decalage_Y = 0;
                    ligne_joueur += 1;
                    ligne_enemie_random += 1;
                }
            }
        }

        static void Generer_Position_Depart_Random()
        {

            do
            {
                col_depart_random = Generateur.Next() % (28 - 1 + 1) + 1;
                ligne_depart_random = Generateur.Next() % (18 - 3 + 1) + 3;
            } while (Grille_Labyrinthe[col_depart_random, ligne_depart_random] != 2);
            ligne_Cible = ligne_depart_random;

        }


        static void Generer_Piece()
        {   

            for (int compteur  = 0; compteur < 20; compteur++)
            {
                do
                {
                    col_piece_random = Generateur.Next() % 29;
                    ligne_piece_random = Generateur.Next() % 19;
                } while (Grille_Labyrinthe[col_piece_random, ligne_piece_random] != 0);
                Grille_Labyrinthe[col_piece_random, ligne_piece_random] = 3;

            }

        }

        static void Animation_Piece()
        {
            if (Mouvement_Piece == true)
            {
                Hauteur_Piece += 0.006;
                Largeur_Piece += 0.006;

                if (Hauteur_Piece > 1 || Largeur_Piece > 1)
                {
                    Hauteur_Piece = 1;
                    Largeur_Piece = 1;

                }
            }
            if (Hauteur_Piece == 1 || Largeur_Piece == 1)
            {
                Mouvement_Piece = false;

            }

            if (Mouvement_Piece == false)
            {
                Hauteur_Piece -= 0.006;
                Largeur_Piece -= 0.006;

                if (Hauteur_Piece < 0.1 || Largeur_Piece < 0.1)
                {
                    Hauteur_Piece = 0.1;
                    Largeur_Piece = 0.1;
                }
            }

            if (Hauteur_Piece == 0.1 || Largeur_Piece == 0.1)
            {
                Mouvement_Piece = true;
            }
        }

        static void Retourner_Perso()
        {
            id_texture_perso1 = id_texture_perso1_Inversé;


        }

        static void Retourner_PersoV2()
        {
            id_texture_perso1 = id_texture_perso1V2;
        }

        static void Animation_Gauche()
        {
            if ((col_joueur + ligne_joueur) % 2 == 0)
            {
                id_texture_perso1 = id_texture_perso1_Inversé;
            }

            else
            {
                id_texture_perso1 = id_texture_perso2_Inversé;
            }



        }

        static void Animation_Droite()
        {
            if ((col_joueur + ligne_joueur) % 2 == 0)
            {
                id_texture_perso1 = id_texture_perso1V2;
            }

            else
            {
                id_texture_perso1 = id_texture_perso2;
            }



        }

        static void Tirer()
        {

            if (id_texture_perso1 == id_texture_perso1V2 || id_texture_perso1 == id_texture_perso2)
            {  

                    OUTILS.Affiche_Sprite(id_texture_tire2, X + 1, Y, 0, 1, 1);

               if (Grille_Labyrinthe[col_joueur+1, ligne_joueur] == 10)
               {
                   Grille_Labyrinthe[col_joueur + 1, ligne_joueur] = 12;
               }
            }

            if (id_texture_perso1 == id_texture_perso1_Inversé || id_texture_perso1 ==  id_texture_perso2_Inversé)
            {

                    OUTILS.Affiche_Sprite(id_texture_tire2, X - 1, Y, 0, 1, 1);

            
                if (Grille_Labyrinthe[col_joueur - 1, ligne_joueur] == 9)
                {
                    Grille_Labyrinthe[col_joueur - 1, ligne_joueur] = 12;
                }
            }
        }



        static void Generer_Enemie_Aleatoire()
        {

            for (int compteur = 0; compteur < 15; compteur++)
            {
                if (compteur == 14)
                {
                    do
                    {

                        col_enemie_random = Generateur.Next() % 29;
                        ligne_enemie_random = Generateur.Next() % 19;
                    } while (Grille_Labyrinthe[col_enemie_random, ligne_enemie_random] != 0 || ligne_enemie_random != ligne_Cible
                    || Grille_Labyrinthe[col_enemie_random + 1, ligne_enemie_random] == 1 
                    || Grille_Labyrinthe[col_enemie_random + 1, ligne_enemie_random] == 11
                    || Grille_Labyrinthe[col_enemie_random - 1, ligne_enemie_random] == 1
                    || Grille_Labyrinthe[col_enemie_random - 1, ligne_enemie_random] == 11
                    || Grille_Labyrinthe[col_enemie_random, ligne_enemie_random] == 99);

                    Grille_Labyrinthe[col_enemie_random, ligne_enemie_random] = 9;
                }
                else
                {
                    do
                    {

                        col_enemie_random = Generateur.Next() % 29;
                        ligne_enemie_random = Generateur.Next() % 19;
                    } while (Grille_Labyrinthe[col_enemie_random, ligne_enemie_random] != 0
                    || Grille_Labyrinthe[col_enemie_random + 1, ligne_enemie_random] == 1
                    || Grille_Labyrinthe[col_enemie_random + 1, ligne_enemie_random] == 11
                    || Grille_Labyrinthe[col_enemie_random - 1, ligne_enemie_random] == 1
                    || Grille_Labyrinthe[col_enemie_random - 1, ligne_enemie_random] == 11
                    || Grille_Labyrinthe[col_enemie_random, ligne_enemie_random] == 99);

                    Grille_Labyrinthe[col_enemie_random, ligne_enemie_random] = 9;
                }


            }

        }





        static void Retournement_Enemies()
        {
            if (id_texture_perso1 == id_texture_perso1V2 || id_texture_perso1 == id_texture_perso2 && ligne_joueur == ligne_enemie_random)
            {
                if (Grille_Labyrinthe[col_joueur + 3, ligne_joueur] == 9)
                {
                    Grille_Labyrinthe[col_joueur + 3, ligne_joueur] = 10;
                }

                if (Grille_Labyrinthe[col_joueur + 2, ligne_joueur] == 9)
                {
                    Grille_Labyrinthe[col_joueur + 2, ligne_joueur] = 10;
                }


                if (Grille_Labyrinthe[col_joueur + 1, ligne_joueur] == 9)
                {
                    Grille_Labyrinthe[col_joueur + 1, ligne_joueur] = 10;
                }

                if (Grille_Labyrinthe[col_joueur + 4, ligne_joueur] == 10)
                {
                    Grille_Labyrinthe[col_joueur + 4, ligne_joueur] = 9;
                }

                if (Grille_Labyrinthe[col_joueur, ligne_joueur + 1] == 10)
                {
                    Grille_Labyrinthe[col_joueur, ligne_joueur + 1] = 9;
                }

                if (Grille_Labyrinthe[col_joueur + 1, ligne_joueur + 1] == 10)
                {
                    Grille_Labyrinthe[col_joueur + 1, ligne_joueur + 1] = 9;
                }

                if (Grille_Labyrinthe[col_joueur + 2, ligne_joueur + 1] == 10)
                {
                    Grille_Labyrinthe[col_joueur + 2, ligne_joueur + 1] = 9;
                }

                if (Grille_Labyrinthe[col_joueur + 3, ligne_joueur + 1] == 10)
                {
                    Grille_Labyrinthe[col_joueur + 3, ligne_joueur + 1] = 9;
                }

                if (Grille_Labyrinthe[col_joueur, ligne_joueur - 1] == 10)
                {
                    Grille_Labyrinthe[col_joueur, ligne_joueur - 1] = 9;
                }

                if (Grille_Labyrinthe[col_joueur + 1, ligne_joueur - 1] == 10)
                {
                    Grille_Labyrinthe[col_joueur + 1, ligne_joueur - 1] = 9;
                }

                if (Grille_Labyrinthe[col_joueur + 2, ligne_joueur - 1] == 10)
                {
                    Grille_Labyrinthe[col_joueur + 2, ligne_joueur - 1] = 9;
                }

                if (Grille_Labyrinthe[col_joueur + 3, ligne_joueur - 1] == 10)
                {
                    Grille_Labyrinthe[col_joueur + 3, ligne_joueur - 1] = 9;

                }
            }
            if (id_texture_perso1 == id_texture_perso1_Inversé || id_texture_perso1 == id_texture_perso2_Inversé && ligne_joueur == ligne_enemie_random)
            {
                if (Grille_Labyrinthe[col_joueur + 3, ligne_joueur] == 9)
                {
                    Grille_Labyrinthe[col_joueur + 3, ligne_joueur] = 10;
                }

                if (Grille_Labyrinthe[col_joueur + 2, ligne_joueur] == 9)
                {
                    Grille_Labyrinthe[col_joueur + 2, ligne_joueur] = 10;
                }

                if (Grille_Labyrinthe[col_joueur + 1, ligne_joueur] == 9)
                {
                    Grille_Labyrinthe[col_joueur + 1, ligne_joueur] = 10;
                }

                if (Grille_Labyrinthe[col_joueur + 4, ligne_joueur] == 10)
                {
                    Grille_Labyrinthe[col_joueur + 4, ligne_joueur] = 9;

                }

                if (Grille_Labyrinthe[col_joueur, ligne_joueur+1] == 10)
                {
                    Grille_Labyrinthe[col_joueur, ligne_joueur + 1] = 9;
                }

                if (Grille_Labyrinthe[col_joueur + 1, ligne_joueur + 1] == 10)
                {
                    Grille_Labyrinthe[col_joueur + 1, ligne_joueur + 1] = 9;
                }

                if (Grille_Labyrinthe[col_joueur + 2, ligne_joueur + 1] == 10)
                {
                    Grille_Labyrinthe[col_joueur + 2, ligne_joueur + 1] = 9;
                }

                if (Grille_Labyrinthe[col_joueur + 3, ligne_joueur + 1] == 10)
                {
                    Grille_Labyrinthe[col_joueur + 3, ligne_joueur + 1] = 9;
                }

                if (Grille_Labyrinthe[col_joueur, ligne_joueur - 1] == 10)
                {
                    Grille_Labyrinthe[col_joueur, ligne_joueur - 1] = 9;
                }

                if (Grille_Labyrinthe[col_joueur + 1, ligne_joueur - 1] == 10)
                {
                    Grille_Labyrinthe[col_joueur + 1, ligne_joueur - 1] = 9;
                }

                if (Grille_Labyrinthe[col_joueur + 2, ligne_joueur - 1] == 10)
                {
                    Grille_Labyrinthe[col_joueur + 2, ligne_joueur - 1] = 9;
                }

                if (Grille_Labyrinthe[col_joueur + 3, ligne_joueur - 1] == 10)
                {
                    Grille_Labyrinthe[col_joueur + 3, ligne_joueur - 1] = 9;
                }
            

            }
        }
        static int compteur;
        static void Tire_Enemie()
        {

            if (Grille_Labyrinthe[col_joueur + 3, ligne_joueur] == 10 )
            
            {
                Chrono_Tire.Start();
                if (Chrono_Tire.ElapsedMilliseconds >= 500)
                {
                    Grille_Labyrinthe[col_joueur + 2, ligne_joueur] = 14;

                    
                }

                if (Chrono_Tire.ElapsedMilliseconds >= 1000)
                {
                    Grille_Labyrinthe[col_joueur + 1, ligne_joueur] = 14;
                }

                if (Chrono_Tire.ElapsedMilliseconds >= 1500)
                {
                    Grille_Labyrinthe[col_joueur , ligne_joueur] = 13;
                }



            }

            if (Grille_Labyrinthe[col_joueur + 2, ligne_joueur] == 10)

            {
                Chrono_Tire.Start();
                if (Chrono_Tire.ElapsedMilliseconds >= 500)
                {
                    Grille_Labyrinthe[col_joueur + 1, ligne_joueur] = 14;


                }

                if (Chrono_Tire.ElapsedMilliseconds >= 1000)
                {
                    Grille_Labyrinthe[col_joueur, ligne_joueur] = 13;
                }


            }

            if (Grille_Labyrinthe[col_joueur + 1, ligne_joueur] == 10)

            {
                Chrono_Tire.Start();
                if (Chrono_Tire.ElapsedMilliseconds >= 500)
                {
                    Grille_Labyrinthe[col_joueur, ligne_joueur] = 13;


                }


            }





            if (Grille_Labyrinthe[col_joueur - 3, ligne_joueur] == 9)

            {
                Chrono_Tire.Start();
                if (Chrono_Tire.ElapsedMilliseconds >= 500)
                {
                    Grille_Labyrinthe[col_joueur - 2, ligne_joueur] = 14;


                }

                if (Chrono_Tire.ElapsedMilliseconds >= 1000)
                {
                    Grille_Labyrinthe[col_joueur - 1, ligne_joueur] = 14;
                }

                if (Chrono_Tire.ElapsedMilliseconds >= 1500)
                {
                    Grille_Labyrinthe[col_joueur, ligne_joueur] = 13;
                }



            }

            if (Grille_Labyrinthe[col_joueur - 2, ligne_joueur] == 9)

            {
                Chrono_Tire.Start();
                if (Chrono_Tire.ElapsedMilliseconds >= 500)
                {
                    Grille_Labyrinthe[col_joueur - 1, ligne_joueur] = 14;


                }

                if (Chrono_Tire.ElapsedMilliseconds >= 1000)
                {
                    Grille_Labyrinthe[col_joueur, ligne_joueur] = 13;
                }


            }

            if (Grille_Labyrinthe[col_joueur - 1, ligne_joueur] == 9)

            {
                Chrono_Tire.Start();
                if (Chrono_Tire.ElapsedMilliseconds >= 500)
                {
                    Grille_Labyrinthe[col_joueur, ligne_joueur] = 13;


                }


            }





            if (Grille_Labyrinthe[col_joueur, ligne_joueur] == 13 )
            {
                Chrono_Tire.Stop();
                Chrono_Tire.Reset();

                col_joueur = col_depart_random;
                ligne_joueur = ligne_depart_random;

            }

            if (Grille_Labyrinthe[col_joueur + 3, ligne_joueur] != 10 && Grille_Labyrinthe[col_joueur + 2, ligne_joueur] != 10
                && Grille_Labyrinthe[col_joueur + 1, ligne_joueur] != 10
                && Grille_Labyrinthe[col_joueur - 3, ligne_joueur] != 9 && Grille_Labyrinthe[col_joueur - 2, ligne_joueur] != 9
                && Grille_Labyrinthe[col_joueur - 1, ligne_joueur] != 9)
            {
                for (int ligne = 0; ligne < Grille_Labyrinthe.GetLength(1); ligne++)
                {
                    for (int col = 0; col < Grille_Labyrinthe.GetLength(0); col++)
                    {
                        if (Grille_Labyrinthe[col, ligne] == 14 || Grille_Labyrinthe[col, ligne] == 13)
                        {
                            Grille_Labyrinthe[col, ligne] = 0;
                        }
                    }
                }
                Chrono_Tire.Stop();
                Chrono_Tire.Reset();
            }



        }

        static void Score_Joueur()
        {
            OUTILS.Affiche_Chaine($"pieces restantes : {nb_pieces_restantes}", 0, 1, 0, 5);

            if (Grille_Labyrinthe[col_joueur, ligne_joueur] == 3)
            {
                Grille_Labyrinthe[col_joueur, ligne_joueur] = 0;
                nb_pieces_restantes--;
            }

            if (nb_pieces_restantes == 0)
            {
                for (int compteur = 0; compteur < 20; compteur++)
                {
                    do
                    {
                        col_piece_random = Generateur.Next() % 29;
                        ligne_piece_random = Generateur.Next() % 19;
                    } while (Grille_Labyrinthe[col_piece_random, ligne_piece_random] != 0);
                    Grille_Labyrinthe[col_piece_random, ligne_piece_random] = 3;

                }
                nb_pieces_restantes = 20;

                for (int ligne =0; ligne < Grille_Labyrinthe.GetLength(1);  ligne++)
                {
                    for (int col = 0; col < Grille_Labyrinthe.GetLength(0); col++)
                    {
                        if (Grille_Labyrinthe[col, ligne] == 9 || Grille_Labyrinthe[col, ligne] == 10
                            || Grille_Labyrinthe[col, ligne] == 12)
                        {
                            Grille_Labyrinthe[col, ligne] = 0;
                        }
                    }
                }
                for (int compteur = 0; compteur < 15; compteur++)
                {
                    if (compteur == 14)
                    {
                        do
                        {

                            col_enemie_random = Generateur.Next() % 29;
                            ligne_enemie_random = Generateur.Next() % 19;
                        } while (Grille_Labyrinthe[col_enemie_random, ligne_enemie_random] != 0 || ligne_enemie_random != ligne_Cible
                        || Grille_Labyrinthe[col_enemie_random + 1, ligne_enemie_random] == 1
                        || Grille_Labyrinthe[col_enemie_random + 1, ligne_enemie_random] == 11
                        || Grille_Labyrinthe[col_enemie_random - 1, ligne_enemie_random] == 1
                        || Grille_Labyrinthe[col_enemie_random - 1, ligne_enemie_random] == 11
                        || Grille_Labyrinthe[col_enemie_random, ligne_enemie_random] == 99);

                        Grille_Labyrinthe[col_enemie_random, ligne_enemie_random] = 9;
                    }
                    else
                    {
                        do
                        {

                            col_enemie_random = Generateur.Next() % 29;
                            ligne_enemie_random = Generateur.Next() % 19;
                        } while (Grille_Labyrinthe[col_enemie_random, ligne_enemie_random] != 0
                        || Grille_Labyrinthe[col_enemie_random + 1, ligne_enemie_random] == 1
                        || Grille_Labyrinthe[col_enemie_random + 1, ligne_enemie_random] == 11
                        || Grille_Labyrinthe[col_enemie_random - 1, ligne_enemie_random] == 1
                        || Grille_Labyrinthe[col_enemie_random - 1, ligne_enemie_random] == 11
                        || Grille_Labyrinthe[col_enemie_random, ligne_enemie_random] == 99);

                        Grille_Labyrinthe[col_enemie_random, ligne_enemie_random] = 9;
                    }


                }


            }
        }
        static void Initialisation_Animation()
        {
            Charger_Texture();
            Creation_Grille();
            Generer_Position_Depart_Random();
            Generer_Enemie_Aleatoire();
            Generer_Piece();
            col_joueur = col_depart_random;
            ligne_joueur = ligne_depart_random;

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
            Animation_Piece();
            Retournement_Enemies();
            Tire_Enemie();
            Score_Joueur();
            if (Vers_Droite == true)
            {   
                Deplacer_Droite();
            }

            if (Vers_Gauche == true)
            {
                Deplacer_Gauche();
            }

            if (Vers_Haut == true)
            {
                Deplacer_Haut();
            }

            if (Vers_Bas == true)
            {
                Deplacer_Bas();
            }

            if (Position_Gauche == true)
            {
                Animation_Gauche();
            }

            if (Position_Droite == true)
            {
                Animation_Droite();
            }

            if (Detection_tire == true)
            {
                Tirer();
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
            

            if (P_Touche == 'A')
            {
                Console.WriteLine(Chrono_Tire);
            }

            if (P_Touche == 'E' || P_Touche == 'e')
            {
                Detection_tire = true;
            }

            if (P_Touche == 'D' || P_Touche == 'd')
            {   
                 
                Vers_Droite = true;
                Position_Droite = true;
                Retourner_PersoV2();
                

            }

            if (P_Touche == 'Q' || P_Touche == 'q')
            {
                Vers_Gauche = true;
                Position_Gauche = true;

                Retourner_Perso();
            }

            if (P_Touche == 'Z' || P_Touche == 'z')
            {
                Vers_Haut = true;

                if (id_texture_perso1 == id_texture_perso1V2 || id_texture_perso1 == id_texture_perso2)
                {
                    Position_Droite = true;
                }

                if (id_texture_perso1 == id_texture_perso1_Inversé || id_texture_perso1 == id_texture_perso2_Inversé)
                {
                    Position_Gauche = true;
                }
            }

            if (P_Touche == 'S' || P_Touche == 's')
            {
                Vers_Bas = true;
                if (id_texture_perso1 == id_texture_perso1V2 || id_texture_perso1 == id_texture_perso2)
                {
                    Position_Droite = true;
                }

                if (id_texture_perso1 == id_texture_perso1_Inversé || id_texture_perso1 == id_texture_perso2_Inversé)
                {
                    Position_Gauche = true;
                }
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

            if (P_Touche == 'E' || P_Touche == 'e')
            {
                Detection_tire = false;
            }

            if (P_Touche == 'D' || P_Touche == 'd')
            {
                    Vers_Droite = false;
                Position_Droite = false;
            }

            if (P_Touche == 'Q' || P_Touche == 'q')
            {
                Vers_Gauche = false;
                Position_Gauche = false;
            }

            if (P_Touche == 'Z' || P_Touche == 'z')
            {
                Vers_Haut = false;
                if (id_texture_perso1 == id_texture_perso1V2 || id_texture_perso1 == id_texture_perso2)
                {
                    Position_Droite = false;
                }

                if (id_texture_perso1 == id_texture_perso1_Inversé || id_texture_perso1 == id_texture_perso2_Inversé)
                {
                    Position_Gauche = false;
                }
            }

            if (P_Touche == 'S' || P_Touche == 's')
            {
                Vers_Bas = false;
               
                if (id_texture_perso1 == id_texture_perso1V2 || id_texture_perso1 == id_texture_perso2)
                {
                    Position_Droite = false;
                }

                if (id_texture_perso1 == id_texture_perso1_Inversé || id_texture_perso1 == id_texture_perso2_Inversé)
                {
                    Position_Gauche = false;
                }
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
