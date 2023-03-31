#region Usings
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
//using NaughtyAttributes;
#endregion

namespace Bloodraw
{
    public class Bloodraw
    {
        private static string ModPrefix = " <color=#FF2100>-BR5</color>";

        public static void ModAPIRegister(string Item_name = "New Mod Item", string Description = "", string ID = "", string OriginalItem = "Brick", string Category = "Misc.", string Item_icon = "", Action<GameObject> AfterSpawn_ = null)
        { ModAPI.Register(new Modification() { NameOverride = GetModItemNameResult(Item_name), DescriptionOverride = Description + "</color><alpha=#00>\n\n\n", NameToOrderByOverride = "BloodRawV_" + ID, OriginalItem = ModAPI.FindSpawnable(OriginalItem), CategoryOverride = ModAPI.FindCategory(Category), ThumbnailOverride = LoadSprite_ITEM_ICON("sprites/icon/" + Item_icon + ".png"), AfterSpawn = AfterSpawn_ }); }

        public static Sprite LoadSprite_ITEM_ICON(string path)
        {
            Sprite result;
            result = ModAPI.LoadSprite(path);
            if (result == null)
            {
                result = ModAPI.LoadSprite("sprites/icon/no_icon.png");
            }
            return result;
        }

        public static void Register_Instance_Jar(GameObject Instance, string LiquidID = "Empty")
        {
            if (LiquidID != "Empty")
            {
                GameObject.Destroy(Instance.transform.Find("liquid").gameObject.GetComponent<SortingLayerChild>());
                Instance.GetComponent<FlaskBehaviour>().StartLiquid.LiquidID = LiquidID;
            }
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/packet_outline.png");
            Instance.AddComponent<CreateOutline_BloodEye>().AfterOutlineTexture = ModAPI.LoadSprite("sprites/packet.png");
            Instance.GetComponent<SpriteRenderer>().sortingOrder = 2;
            var phys = Instance.GetComponent<PhysicalBehaviour>();
            var prop = ModAPI.FindPhysicalProperties("Plastic");
            phys.Properties = prop;
        }
        public static void Register_Instance_Syringe(GameObject Instance, string LiquidID = "Empty", bool Finite = true)
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/a.png");
            UnityEngine.Object.Destroy(Instance.GetComponent<EmptySyringe>());
            if (LiquidID != "Empty")
            {
                Instance.AddComponent<BloodEye_Syringe>().L_ID = LiquidID;
                Instance.GetComponent<BloodEye_Syringe>().Finite = Finite;
            }
            else
            {
                EmptySyringe ES = Instance.AddComponent<EmptySyringe>();
                ES.CanToggleInfinite = false;
                ES.Finite = true;
            }
            Instance.GetComponent<BoxCollider2D>().size = Instance.GetComponent<BoxCollider2D>().size - new Vector2(0, 0.075f);
        }

        public static void Register_Instance_Bottle(GameObject Instance, string LiquidID = "Empty")
        {
            UnityEngine.Object.Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
            UnityEngine.Object.Destroy(Instance.GetComponent<VaseBehaviour>());
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/botlana_outline.png");
            Instance.AddComponent<CreateOutline_BloodEye>().AfterOutlineTexture = ModAPI.LoadSprite("sprites/botlana.png");
            BloodEye.Replace_LiquidSpreadAoEBehaviour(Instance.GetComponent<LiquidSpreadAoEBehaviour>());

            if (LiquidID == "Empty")
            {
                Instance.GetComponent<FlaskBehaviour>().NewlySpawned = false;
            }
            else
            {
                Instance.GetComponent<FlaskBehaviour>().StartLiquid.LiquidID = LiquidID;
                Instance.GetComponent<FlaskBehaviour>().Capacity = 2.8f;
                Instance.GetComponent<FlaskBehaviour>().StartLiquid.Amount = 0f;//(UnityEngine.Random.Range(5, 9) / 10);
                Instance.GetComponent<BloodContainer>().AddLiquid(Liquid.GetLiquid(LiquidID),UnityEngine.Random.Range(15,28)/10);

            }

        }

        public static void ModAPIRegister_AlredyLiquid(string LiquidID, string Author, string iconPacket, string iconSyringe, string iconBottle, string ExtraID = "", bool SyringeFinity = true)
        {
            Create_Liquid_Package_And_Syringe(LiquidID, Liquid.GetLiquid(LiquidID), Author, iconPacket, iconSyringe, iconBottle, ExtraID, SyringeFinity);
        }

        public static void ModAPIRegister_AddNewLiquid(string LiquidID, Liquid LiquidScript, string Author, string iconPacket, string iconSyringe, string iconBottle, string ExtraID = "", bool SyringeFinity = true)
        {
            Liquid.Register(LiquidID, LiquidScript);
            ModAPIRegister_AlredyLiquid(LiquidID, Author, iconPacket, iconSyringe, iconBottle, ExtraID, SyringeFinity);
        }

        public static void Create_Liquid_Package_And_Syringe(string LiquidID, Liquid LiquidNew, string Author, string iconPacket, string iconSyringe, string iconBottle, string ExtraID = "", bool SyringeFinity = true)
        {
            ModAPIRegister(
                 "Package with " + LiquidNew.GetDisplayName(),
                 "Idea by " + Author + "</color>",
                  "8_" + ExtraID + LiquidID,
                  "Blood Flask",
                  "Old Blood Eye",
                  iconPacket,
                  (Instance) =>
            {
                Register_Instance_Jar(Instance, LiquidID);
            });

            ModAPIRegister(
                "Syringe with " + LiquidNew.GetDisplayName(),
                "Idea by " + Author + "</color>",
                "8_" + ExtraID + LiquidID + "_s",
                "Empty Syringe",
                "Old Blood Eye",
                iconSyringe,
                (Instance) =>
            {
                Register_Instance_Syringe(Instance, LiquidID, SyringeFinity);
            });

            ModAPIRegister(
                "Bottle with " + LiquidNew.GetDisplayName(),
                "Idea by " + Author + "</color>",
                "8_" + ExtraID + LiquidID + "_b",
                "Bottle",
                "Old Blood Eye",
                iconBottle,
                (Instance) =>
            {
                Register_Instance_Bottle(Instance, LiquidID);
            });
        }

        public static string GetModItemNameResult(string ItemName)
        {
            return "<color=#FFFFFF>" + ItemName + ModPrefix;
        }

        #region Mod Values
        private static Material GlowingMetal;
        #endregion

        public static void StartMod()
        {
            GameObject MetalMaterialPrefab = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
            GlowingMetal = MetalMaterialPrefab.GetComponent<SpriteRenderer>().sharedMaterial;
            GlowingMetal.name = "GlowingMetal";
            UnityEngine.Object.Destroy(MetalMaterialPrefab);

            SpriteRenderer SR = GameObject.Find("Thumbnail Creator/Background").GetComponent<SpriteRenderer>();
            SR.sprite = ModAPI.LoadSprite("sprites/thum.png", 256f / 35f); ;
        }

        public static bool LoadedCopyObject(GameObject Instance)
        {
            bool b = false;
            BloodEye_CopyFix CopyFix = Instance.GetComponent<BloodEye_CopyFix>();
            if (CopyFix != null) { b = true; }
            else
            {
                Instance.AddComponent<BloodEye_CopyFix>();
            }
            return b;
        }

        public static void Main()
        {
            StartMod();
            CategoryCreator.Create(ModAPI.LoadSprite("sprites/icon/icon.png"), "Old Blood Eye", "", false);
            CategoryCreator.Create(ModAPI.LoadSprite("sprites/icon/icon_new.png"), "Blood Raw 5", "", true);

            /*
             0_* = new
             0 = peoples and etc
             1 = fireguns
             2 = meles
             3 = small items
             4 = items
             5 = interactive items
             6 = explosive
             7 = etc
             8 = liquid
             */

            ModAPIRegister(
                "Empty Package",
                "Idea by <color=green>Woowz11</color>",
                "8_1AAA_Base_Empty",
                "Flask",
                "Old Blood Eye",
                "blood_packet",
                (Instance) =>
            {
                Register_Instance_Jar(Instance);
            });
            ModAPIRegister(
                 "Empty Syringe",
                 "Idea by <color=green>Woowz11</color>",
                 "8_1AAA_Base_Empty_s",
                 "Empty Syringe",
                 "Old Blood Eye",
                 "drugs_real",
                 (Instance) =>
             {
                 Register_Instance_Syringe(Instance);
             });

            ModAPIRegister(
                "Empty Bottle",
                "Idea by <color=green>Woowz11</color>",
                "8_1AAA_Base_Empty_b",
                "Bottle",
                "Old Blood Eye",
                "debug",
                (Instance) =>
            {
                Register_Instance_Bottle(Instance);
            });
            ModAPIRegister_AddNewLiquid("BLRAW_WATER", new BloodEye_L_Water(), "<color=green>Woowz11", "water", "drugs_water", "debug", "AAA_Base_");
            ModAPIRegister_AddNewLiquid("BLRAW_NITROGEN_LIQUID", new BloodEye_L_Nitrogen(), "<color=green>Woowz11", "gas", "liquid", "debug", "", false);
            ModAPIRegister_AddNewLiquid("BLRAW_SALINE", new BloodEye_L_Saline(), "<color=red>PavkaLakar", "salmon", "fsih", "debug");
            ModAPIRegister_AlredyLiquid("BLOOD", "<color=white>Original Game", "blody", "NO_MY_BLOOD", "debug", "", false);
            ModAPIRegister_AddNewLiquid("BLRAW_ZOMBIE_LIQUID", new BloodEye_L_Zombie(), "<color=green>Woowz11", "z", "z_eto_kotorie_tipo_za_rosiu_znak_voprosa", "debug", "", false);

            ModAPIRegister(
                "Metal barrel",
                "From <color=yellow>[Old Blood Eye 1]",
                "4_barrel",
                "Plastic Barrel",
                "Old Blood Eye",
                "barrelition",
                (Instance) =>
            {
                Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/metalicbarel.png");
                var phys = Instance.GetComponent<PhysicalBehaviour>();
                var prop = ModAPI.FindPhysicalProperties("Flammable metal");
                prop.Flammability = 0f;
                prop.Burnrate = 0f;
                phys.Properties = prop;
                Instance.AddComponent<GlowingHotMetalBehaviour>();
                Instance.GetComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
                FlaskBehaviour Container = Instance.AddComponent<FlaskBehaviour>();
                Container.Capacity = 50;
            });

            ModAPIRegister(
                "Atom Bomb",
                "From <color=yellow>[Old Blood Eye 1]",
                "6_zatombomb",
                "Atom Bomb",
                "Old Blood Eye",
                "atumiusbombus",
                (Instance) =>
            {
                UnityEngine.Object.Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
                Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/atomicbomb.png");
                UnityEngine.Object.Destroy(Instance.GetComponent<FlaskBehaviour>());
            });

            ModAPIRegister(
                "Yellow Atom Bomb",
                "From <color=yellow>[Old Blood Eye 1]",
                "6_zatombomb_yellow",
                "Atom Bomb",
                "Old Blood Eye",
                "sus",
                (Instance) =>
            {
                UnityEngine.Object.Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
                Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/yellowawfulbob.png");
                UnityEngine.Object.Destroy(Instance.GetComponent<FlaskBehaviour>());
            });

            ModAPIRegister(
                "Pipes Atom Bomb",
                "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 1]",
                "6_zatombomb_pipes",
                "Atom Bomb",
                "Old Blood Eye",
                "radiationeyebomb",
                (Instance) =>
            {
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/greenbrick.png");
                Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                {
                        ModAPI.LoadSprite("sprites/greenbrick.png"),
                        ModAPI.LoadSprite("sprites/dragobrick.png"),

               };
            });

            ModAPIRegister(
                "Knife",
                "From <color=yellow>[Blood Eye 1]\n</color>And from <color=yellow>[old Blood Eye 2]",
                "2_knife",
                "Knife",
                "Old Blood Eye",
                "knifaknuf",
                (Instance) =>
            {
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/knife.png");
                Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                {
                        ModAPI.LoadSprite("sprites/knife.png"),
                        ModAPI.LoadSprite("sprites/knife0.png"),

               };
            });

            ModAPIRegister(
                "Fat Knife",
                "From <color=yellow>[Old Blood Eye 1]",
                "2_knife_zfat",
                "Knife",
                "Old Blood Eye",
                "fartknife",
                (Instance) =>
            {
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/fatknife.png");
            });

            ModAPIRegister(
                "Old Human",
                "From <color=yellow>[Blood Eye 1]",
                "0_old_human",
                "Human",
                "Old Blood Eye",
                "homosapien",
                (Instance) =>
            {
                var skin = ModAPI.LoadTexture("sprites/mujik.png");
                var flesh = ModAPI.LoadTexture("sprites/FleshBody.png");
                var bone = ModAPI.LoadTexture("sprites/Skeleton.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);
                BloodEye.SetHumanNewNeck(Instance);
            });

            ModAPIRegister(
                "Stick",
                "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 2]",
                "3_stick",
                "Stick",
                "Old Blood Eye",
                "Stickstuk",
                (Instance) =>
            {
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/stick.png");
                Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                 {
                        ModAPI.LoadSprite("sprites/stick.png"),
                        ModAPI.LoadSprite("sprites/stick_omg.png"),
                 };
            });

            ModAPIRegister(
                "Rod",
                "From <color=yellow>[Old Blood Eye 1]",
                "3_stick_metal",
                "Rod",
                "Old Blood Eye",
                "rod",
                (Instance) =>
            {
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/rod.png");
            });

            ModAPIRegister(
                "Fire Extinguisher",
                "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 2]",
                "5_fireextinguisher",
                "Fire Extinguisher",
                "Old Blood Eye",
                "firextutler",
                (Instance) =>
            {
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/Fire extinguisher2.png");
                Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                 {
                        ModAPI.LoadSprite("sprites/Fire_extinguisher.png"),
                        ModAPI.LoadSprite("sprites/Fire_extinguisher1.png"),
                        ModAPI.LoadSprite("sprites/Fire_extinguisher2.png"),

                 };
                Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
            });

            ModAPIRegister(
               "Plastic Barrel",
               "From <color=yellow>[Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 2]",
               "4_barrel_plastic",
               "Plastic Barrel",
               "Old Blood Eye",
               "barrelitionplastition",
               (Instance) =>
           {
               Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/plasticbarrel.png");
               Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                        ModAPI.LoadSprite("sprites/plasticbarrel.png"),
                        ModAPI.LoadSprite("sprites/barselona.png"),

               };
               FlaskBehaviour Container = Instance.AddComponent<FlaskBehaviour>();
               Container.Capacity = 50;
           });

            ModAPIRegister(
                "M249 <color=#545454>(G1 Submachine Gun)</color>",
                "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 2]\n</color>And from <color=yellow>[Half-Life Texture Pack]",
                "1_hardguns_m249",
                "G1 Submachine Gun",
                "Old Blood Eye",
                "vectorm249g1",
                (Instance) =>
            {
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/Vector.png");
                Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                {
                        ModAPI.LoadSprite("sprites/Vector.png"),
                        ModAPI.LoadSprite("sprites/AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA.png"),
                        ModAPI.LoadSprite("sprites/vector_half_life.png"),

                };
                Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
            });

            ModAPIRegister(
                "Glock 20",
                "From <color=yellow>[Blood Eye 1]",
                "1_pistols_glock20",
                "9mm Pistol",
                "Old Blood Eye",
                "gleck",
                (Instance) =>
            {
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/gleck.png");
                Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
            });

            ModAPIRegister(
                "Glock 17",
                "From <color=yellow>[Old Blood Eye 1]",
                "1_pistols_glock17",
                "9mm Pistol",
                "Old Blood Eye",
                "xcvzbhdghjhjyg",
                (Instance) =>
            {
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/glop.png");
                Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
            });

            ModAPIRegister(
                 "Dart Empty Syringe",
                 "From <color=yellow>[Old Blood Eye 1]",
                 "5_syringe_dart",
                 "Empty Syringe",
                 "Old Blood Eye",
                 "drugs",
                 (Instance) =>
             {
                 Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/emptysyringe.png");
                 UnityEngine.Object.Destroy(Instance.GetComponent<EmptySyringe>());
                 EmptySyringe ES = Instance.AddComponent<EmptySyringe>();
                 ES.CanToggleInfinite = false;
                 ES.Finite = true;
                 Instance.GetComponent<BoxCollider2D>().size = Instance.GetComponent<BoxCollider2D>().size - new Vector2(0, 0.075f);
             });

            ModAPIRegister(
                 "Empty Jar",
                 "Drawn by <color=green>Woowz11",
                 "5_jar",
                 "Flask",
                 "Old Blood Eye",
                 "jar",
                 (Instance) =>
             {
                 Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/jar_outline.png");
                 Instance.AddComponent<CreateOutline_BloodEye>().AfterOutlineTexture = ModAPI.LoadSprite("sprites/jar.png");
                 Instance.GetComponent<SpriteRenderer>().sortingOrder = 2;
                 var phys = Instance.GetComponent<PhysicalBehaviour>();
                 var prop = ModAPI.FindPhysicalProperties("Glass");
                 phys.Properties = prop;
                 FlaskBehaviour Container = Instance.GetComponent<FlaskBehaviour>();
                 Container.Capacity = 14;
             });

            ModAPIRegister(
                 "Large Hammer",
                 "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 1]",
                 "2_hammer_large_old",
                 "Hammer",
                 "Old Blood Eye",
                 "stukstuk",
                 (Instance) =>
             {
                 BloodEye.Make_new_collider(Instance, ModAPI.LoadSprite("sprites/hammer.png"), ModAPI.LoadSprite("sprites/ham_col.png", 10f));
                 Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                        ModAPI.LoadSprite("sprites/hammer.png"),
                        ModAPI.LoadSprite("sprites/LargeHammer.png"),

              };
                 var phys = Instance.GetOrAddComponent<PhysicalBehaviour>();
                 var prop = ModAPI.FindPhysicalProperties("Metal");
                 prop.Conducting = false;
                 prop.Flammability = 0f;
                 prop.Burnrate = 0f;
                 phys.Properties = prop;
             });

            ModAPIRegister(
                "Flat Human",
                "From <color=yellow>[Old Blood Eye 1]",
                "0_old_human_zzzveryold",
                "Human",
                "Old Blood Eye",
                "homosapien3",
                (Instance) =>
            {
                var skin = ModAPI.LoadTexture("sprites/flatskin.png");
                var flesh = ModAPI.LoadTexture("sprites/Meat.png");
                var bone = ModAPI.LoadTexture("sprites/Skeletron.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);
                BloodEye.SetHumanNewNeck(Instance);
            });

            ModAPIRegister(
                "Old Human With Hairs",
                "From <color=yellow>[Old Blood Eye 2]",
                "0_human_hairs",
                "Human",
                "Old Blood Eye",
                "homosapien2",
                (Instance) =>
            {
                var skin = ModAPI.LoadTexture("sprites/Man.png");
                var flesh = ModAPI.LoadTexture("sprites/Longpig.png");
                var bone = ModAPI.LoadTexture("sprites/Skinton.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);
                BloodEye.SetHumanNewNeck(Instance);
            });

            ModAPIRegister(
                 "Android S-356",
                 "From <color=yellow>[Old Blood Eye 1]",
                 "01_old_android",
                 "Android",
                 "Old Blood Eye",
                 "animatronik",
                 (Instance) =>
             {
                 var skin = ModAPI.LoadTexture("sprites/metalman.png");
                 var flesh = ModAPI.LoadTexture("sprites/lsd.png");
                 var bone = ModAPI.LoadTexture("sprites/endoskeleton.png");

                 var person = Instance.GetOrAddComponent<PersonBehaviour>();

                 person.SetBodyTextures(skin, flesh, bone, 1);
                 BloodEye.SetHumanNewNeck(Instance);
             });

            ModAPIRegister(
                 "M16",
                 "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 1]",
                 "1_automat_m16",
                 "Assault Rifle",
                 "Old Blood Eye",
                 "m16",
                 (Instance) =>
             {
                 Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/m16a2.png");
                 Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                  {
                        ModAPI.LoadSprite("sprites/m16a2.png"),
                        ModAPI.LoadSprite("sprites/m16.png"),

               };
                 Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                 Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
             });

            ModAPIRegister(
                "Gorse",
                "<b>Skin</b> From <color=yellow>[Blood eye retexture || unrealized mod]</color>\n<b>Meat & Skeleton</b> Drawn by <color=green>Woowz11",
                "02_gorse",
                "Gorse",
                "Old Blood Eye",
                "genadiygorin",
                (Instance) =>
            {
                var skin = ModAPI.LoadTexture("sprites/gorse.png");
                var flesh = ModAPI.LoadTexture("sprites/gorsemeat.png");
                var bone = ModAPI.LoadTexture("sprites/gorseskeleton.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);
            });

            ModAPIRegister(
                "Baseball Bat",
                "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 1]\n</color>And from <color=yellow>[Old Blood Eye 2]\n</color>And from<color=yellow> [Blood Eye 2]",
                "2_baseball",
                "Baseball Bat",
                "Old Blood Eye",
                "batman",
                (Instance) =>
            {
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/baseball.png");
                Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                  {
                        ModAPI.LoadSprite("sprites/baseball.png"),
                        ModAPI.LoadSprite("sprites/bat.png"),
                        ModAPI.LoadSprite("sprites/blita.png"),
                        ModAPI.LoadSprite("sprites/wodk.png"),

                   };
            });

            ModAPIRegister(
               "Anchor",
               "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 1]",
               "4_anchor",
               "Anchor",
               "Old Blood Eye",
               "yacor",
               (Instance) =>
           {
               BloodEye.Make_new_collider(Instance, ModAPI.LoadSprite("sprites/anchor.png"), ModAPI.LoadSprite("sprites/redepicanchor.png", 10f));
               Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
               {
                        ModAPI.LoadSprite("sprites/anchor.png"),
                        ModAPI.LoadSprite("sprites/bluehernya.png"),

                };
           });

            ModAPIRegister(
                 "Balloon",
                 "From<color=yellow> [Blood Eye 2]",
                 "4_balloon",
                 "Balloon",
                 "Old Blood Eye",
                 "balonpropan",
                 (Instance) =>
             {
                 Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/balonpttr.png");
                 Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                    {
                        ModAPI.LoadSprite("sprites/balonbluden.png"),
                        ModAPI.LoadSprite("sprites/balonbrick.png"),
                        ModAPI.LoadSprite("sprites/balonface.png"),
                        ModAPI.LoadSprite("sprites/balongold.png"),
                        ModAPI.LoadSprite("sprites/balonpttr.png"),
                        ModAPI.LoadSprite("sprites/balonwhite.png"),

                       };
             });

            ModAPIRegister(
             "Metal Balloon",
             "From<color=yellow> [Blood Eye 2]",
             "4_balloon_metal",
             "Balloon",
             "Old Blood Eye",
             "cyberpank",
             (Instance) =>
         {
             Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/baloncyber.png");
             UnityEngine.Object.Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
             UnityEngine.Object.Destroy(Instance.GetComponent<BalloonBehaviour>());
             var phys = Instance.GetComponent<PhysicalBehaviour>();
             var prop = ModAPI.FindPhysicalProperties("Metal");
             phys.Properties = prop;
             Instance.AddComponent<GlowingHotMetalBehaviour>();
             Instance.GetComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
             Instance.GetComponent<Rigidbody2D>().gravityScale = -5;
         });

            ModAPIRegister(
                "AK-47",
                "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 2]",
                "1_automat_ak47",
                "AK-47",
                "Old Blood Eye",
                "ak47",
                (Instance) =>
            {
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/AK47_2.png");
                Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                  {
                        ModAPI.LoadSprite("sprites/AK47.png"),
                        ModAPI.LoadSprite("sprites/AK47_1.png"),
                        ModAPI.LoadSprite("sprites/AK47_2.png"),

                   };
                Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
            });

            ModAPIRegister(
               "Crystal",
               "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 2]\n</color>And from <color=yellow>[Alpha Blood Eye 1]",
               "2_zzz_crystal",
               "Crystal",
               "Old Blood Eye",
               "crystal",
               (Instance) =>
           {
               Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/cristal.png");
               Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                  {
                        ModAPI.LoadSprite("sprites/cristal.png"),
                        ModAPI.LoadSprite("sprites/cristaldragolite.png"),
                        ModAPI.LoadSprite("sprites/cristalic.png"),
                        ModAPI.LoadSprite("sprites/greenolite.png"),

                    };
           });

            ModAPIRegister(
                "Scientist",
                "Drawn by <color=red>PavkaLakar",
                "0_0human_scientist",
                "Human",
                "Old Blood Eye",
                "sfi",
                (Instance) =>
            {
                var skin = ModAPI.LoadTexture("sprites/Scientist.png");
                var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
                var bone = ModAPI.LoadTexture("sprites/Skala.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);
                BloodEye.SetHumanNewNeck(Instance);
            });

            ModAPIRegister(
               "Builder",
               "Drawn by <color=green>Woowz11",
               "0_0human_builder",
               "Human",
               "Old Blood Eye",
               "constructorGelo",
               (Instance) =>
           {
               var skin = ModAPI.LoadTexture("sprites/go_make_new_peoples.png");
               var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
               var bone = ModAPI.LoadTexture("sprites/Skala.png");

               var person = Instance.GetOrAddComponent<PersonBehaviour>();

               person.SetBodyTextures(skin, flesh, bone, 1);
               BloodEye.SetHumanNewNeck(Instance);
           });

            ModAPIRegister(
                "Human",
                "Drawn by <color=green>Woowz11",
                "0_0human_1",
                "Human",
                "Old Blood Eye",
                "bog",
                (Instance) =>
            {
                var skin = ModAPI.LoadTexture("sprites/Man_new_world.png");
                var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
                var bone = ModAPI.LoadTexture("sprites/Skala.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);

                Instance.GetOrAddComponent<MultipleSpriteHumanBehaviour>().person = person;
                Instance.GetComponent<MultipleSpriteHumanBehaviour>().Textures = new Texture2D[]
                {
                            ModAPI.LoadTexture("sprites/Man_new_world.png"),
                            ModAPI.LoadTexture("sprites/Man_new_world2.png"),
                            ModAPI.LoadTexture("sprites/Man_new_world3.png"),
                            ModAPI.LoadTexture("sprites/Man_new_world4.png"),
                            ModAPI.LoadTexture("sprites/Man_new_world5.png"),
                            ModAPI.LoadTexture("sprites/Man_new_world6.png"),
                            ModAPI.LoadTexture("sprites/Man_new_world7.png"),
                            ModAPI.LoadTexture("sprites/Man_new_world8.png"),
                            ModAPI.LoadTexture("sprites/Man_new_world9.png"),
                            ModAPI.LoadTexture("sprites/Man_new_world10.png"),
                };
                BloodEye.SetHumanNewNeck(Instance);

            });

            ModAPIRegister(
                 "Shotgun",
                 "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 1]",
                 "1_shotgun",
                 "Shotgun",
                 "Old Blood Eye",
                 "shotgun",
                 (Instance) =>
             {
                 Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/shotgun.png");
                 BloodEye.Make_new_collider(Instance, ModAPI.LoadSprite("sprites/shotgun.png"), ModAPI.LoadSprite("sprites/shotgun_col.png", 10));
                 Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
               {
                        ModAPI.LoadSprite("sprites/shotgun.png"),
                        ModAPI.LoadSprite("sprites/shotgun_old.png"),

                  };
                 Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                 Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
             });

            ModAPIRegister(
                "PavkaLakar <color=#545454>(Author)</color>",
                "Drawn by <color=red>PavkaLakar",
                "0_0human_author_pavkalakar",
                "Human",
                "Old Blood Eye",
                "pavel",
                (Instance) =>
            {
                var skin = ModAPI.LoadTexture("sprites/PavkaLakar.png");
                var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
                var bone = ModAPI.LoadTexture("sprites/Skala.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();
                person.SetBodyTextures(skin, flesh, bone, 1);


                Instance.GetOrAddComponent<MultipleSpriteHumanBehaviour>().person = person;
                Instance.GetComponent<MultipleSpriteHumanBehaviour>().Textures = new Texture2D[]
                {
                            ModAPI.LoadTexture("sprites/PavkaLakar.png"),
                            ModAPI.LoadTexture("sprites/PavkaLakar_v_golubom_navernoe_gay.png"),
                            ModAPI.LoadTexture("sprites/pavka_moryak.png"),
                };
                BloodEye.SetHumanHeight(Instance, 1.81f);
                BloodEye.SetHumanNewNeck(Instance);
            });

            ModAPIRegister(
               "Truck Driver",
               "Drawn by <color=green>Woowz11 <color=yellow>[Blood Eye 1]",
               "0_0human_truckdriver",
               "Human",
               "Old Blood Eye",
               "vanya",
               (Instance) =>
           {
               var skin = ModAPI.LoadTexture("sprites/dyadya vanya.png");
               var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
               var bone = ModAPI.LoadTexture("sprites/Skala.png");

               var person = Instance.GetOrAddComponent<PersonBehaviour>();

               person.SetBodyTextures(skin, flesh, bone, 1);
               BloodEye.SetHumanNewNeck(Instance);
           });

            ModAPIRegister(
                "Desert Eagle",
                "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 1]",
                "1_pistols_deserteagle",
                "Handcannon",
                "Old Blood Eye",
                "dig",
                (Instance) =>
            {
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/deagle.png");
                GameObject.Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
                Instance.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
               {
                        ModAPI.LoadSprite("sprites/deagle.png"),
                        ModAPI.LoadSprite("sprites/dragodig.png"),
                        ModAPI.LoadSprite("sprites/greendick.png"),

                };
                Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
            });

            ModAPIRegister(
                "MP5A3",
                "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 2]",
                "1_automat_mp5a3",
                "Submachine Gun",
                "Old Blood Eye",
                "mp4",
                (Instance) =>
            {
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/mp4.png");
                Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
               {
                        ModAPI.LoadSprite("sprites/mp3.png"),
                        ModAPI.LoadSprite("sprites/mp4.png"),

              };
                Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
            });

            ModAPIRegister(
                "M1 Garand",
                "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 1]",
                "1_rifle_garand",
                "Rifle",
                "Old Blood Eye",
                "m1",
                (Instance) =>
            {
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/M1Garand.png");
                Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                 {
                        ModAPI.LoadSprite("sprites/M1Garand.png"),
                        ModAPI.LoadSprite("sprites/MGarand.png"),

                };
                Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
            });

            ModAPIRegister(
               "PPSH",
               "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 2]",
               "1_automat_ppsh",
               "Soviet Submachine Gun",
               "Old Blood Eye",
               "ppsh",
               (Instance) =>
           {
               Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/PPSH_2.png");
               Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                 {
                        ModAPI.LoadSprite("sprites/PPSH_2.png"),
                        ModAPI.LoadSprite("sprites/PPSH.png"),
                        ModAPI.LoadSprite("sprites/PPSH_1.png"),

                };
               Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
               Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
           });

            ModAPIRegister(
                "Revolver",
                "From <color=yellow>[Old Blood Eye 1]",
                "1_pistols_revolver",
                "Revolver",
                "Old Blood Eye",
                "revolution",
                (Instance) =>
            {
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/Revolver.png");
                Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
            });

            ModAPIRegister(
                  "Rust Knife",
                  "From <color=yellow>[Blood Eye 2]",
                  "2_knife_rust",
                  "Knife",
                  "Old Blood Eye",
                  "rustgame",
                  (Instance) =>
              {
                  Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/rust.png");
              });

            ModAPIRegister(
                 "Hunting Knife",
                 "From <color=yellow>[Half-Life Texture Pack]",
                 "2_1knife_hunter",
                 "Knife",
                 "Old Blood Eye",
                 "erherhsrknyerljgvsleiiiiiibbbbbbbbbbbbbbbbbbbbbbbbbbbsernserseh",
                 (Instance) =>
             {
                 Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/epic_knife.png");
             });

            ModAPIRegister(
                 "Dynamite",
                 "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 2]",
                 "6_dynamite",
                 "Dynamite",
                 "Old Blood Eye",
                 "png",
                 (Instance) =>
             {
                 Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/dynamite.png");
                 Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                 {
                        ModAPI.LoadSprite("sprites/creeper.png"),
                        ModAPI.LoadSprite("sprites/dynamite.png"),
                        ModAPI.LoadSprite("sprites/jopa.png"),

                     };
             });

            ModAPIRegister(
                 "Crystal Thrower",
                 "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 2]\n</color>And from <color=yellow>[Alpha Blood Eye 1]",
                 "1_zzz_scherbenwerfer",
                 "Scherbenwerfer",
                 "Old Blood Eye",
                 "shish",
                 (Instance) =>
             {
                 Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/scyberscherbenwerfer2077.png");
                 Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
               {
                        ModAPI.LoadSprite("sprites/scyberscherbenwerfer2077.png"),
                        ModAPI.LoadSprite("sprites/scherbewerfer.png"),
                        ModAPI.LoadSprite("sprites/shit.png"),
                        ModAPI.LoadSprite("sprites/natural_scherbewerfer.png"),

                  };
                 Instance.GetOrAddComponent<ProjectileLauncherBehaviour>().projectileAsset = ModAPI.FindSpawnable(GetModItemNameResult("Crystal"));
                 BloodEye.Replace_ProjectileLauncherBehaviour(Instance.GetOrAddComponent<ProjectileLauncherBehaviour>());
                 Instance.GetOrAddComponent<BloodEye_ProjectileLauncherBehaviour>().ProjectileRandomSpritesIdLauncher = true;

                 Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                 Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
             });

            ModAPIRegister(
                 "Battery",
                 "From <color=yellow>[Old Blood Eye 1]",
                 "5_electricity_battery",
                 "Battery",
                 "Old Blood Eye",
                 "battery",
                 (Instance) =>
             {
                 Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/durasel.png");
                 Material NewBatteryMaterial = UnityEngine.Object.Instantiate(Instance.GetComponent<SpriteRenderer>().sharedMaterial);
                 NewBatteryMaterial.SetTexture("_Mask", ModAPI.LoadTexture("sprites/duragizerMask.png"));
                 Instance.GetComponent<SpriteRenderer>().sharedMaterial = NewBatteryMaterial;
                 var phys = Instance.GetComponent<PhysicalBehaviour>();
                 var prop = ModAPI.FindPhysicalProperties("Plastic");
                 phys.Properties = prop;
                 BloodEye.Replace_DamagableMachineryBehaviour(Instance.GetComponent<DamagableMachineryBehaviour>());
             });

            ModAPIRegister(
                "Old Battery",
                "From <color=yellow>[Blood Eye 2]",
                "5_electricity_batteryold",
                "Battery",
                "Old Blood Eye",
                "batteryold",
                (Instance) =>
            {
                Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/battery.png");
                Material NewBatteryMaterial = UnityEngine.Object.Instantiate(Instance.GetComponent<SpriteRenderer>().sharedMaterial);
                NewBatteryMaterial.SetTexture("_Mask", ModAPI.LoadTexture("sprites/batteryMask.png"));
                Instance.GetComponent<SpriteRenderer>().sharedMaterial = NewBatteryMaterial;
                GeneratorBehaviour GB = Instance.GetComponent<GeneratorBehaviour>();
                GB.TargetCharge = 2.5F;
                BloodEye.Replace_DamagableMachineryBehaviour(Instance.GetComponent<DamagableMachineryBehaviour>());
            });

            /*ModAPIRegister(
                 "Test </color>",
                 "Test Object",
                 "0_0_human",
                 "Human",
                 "Old Blood Eye",
                 "debug",
                 (Instance) =>
             {
                 BloodEye.Make_BloodEye_People(Instance, "skin1");
             });*/

            /*ModAPIRegister(
                 "Floodlight",
                 "From <color=yellow>[Old Blood Eye 1]",
                 "5_electricity_floodlight",
                 "Floodlight",
                 "Old Blood Eye",
                 "battery",
                 (Instance) =>
             {
                 Material NewFloodlightMaterial = UnityEngine.Object.Instantiate(Instance.GetComponent<SpriteRenderer>().sharedMaterial);
                 NewFloodlightMaterial.SetTexture("_GlowMask", ModAPI.LoadTexture("sprites/singleLightMask.png"));      
                 Instance.GetComponent<SpriteRenderer>().sharedMaterial = NewFloodlightMaterial;
                 Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/singleLight.png");
                 //BloodEye.Replace_DamagableMachineryBehaviour(Instance.GetComponent<DamagableMachineryBehaviour>());
                 UnityEngine.Object.Destroy(Instance.GetComponent<DamagableMachineryBehaviour>());
             });*/

            ModAPIRegister(
                "Rust Sharp Rod",
                "From <color=yellow>[Blood Eye 2]",
                "2_rustsharprod",
                "Sword",
                "Old Blood Eye",
                "Makereal",
                (Instance) =>
            {
                BloodEye.Make_new_collider(Instance, ModAPI.LoadSprite("sprites/newSword.png"), ModAPI.LoadSprite("sprites/rectangularcollision.png"));
            });

            /*ModAPIRegister(
                "Picsis",
                "Drawn by <color=red>PavkaLakar",
                "0_0picsis",
                "",
                "Old Blood Eye",
                "debug",
                (Instance) =>
            {
                var skin = ModAPI.LoadTexture("sprites/picsis.png");
                var flesh = ModAPI.LoadTexture("sprites/picsismeat.png");
                var bone = ModAPI.LoadTexture("sprites/picsisskeleton.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);
            });*/

            ModAPIRegister(
                 "Bowling Ball",
                 "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 2]",
                 "3_Ball",
                 "Bowling Ball",
                 "Old Blood Eye",
                 "abebe",
                 (Instance) =>
             {
                 Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/Balls1.png");
                 Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                 {
                        ModAPI.LoadSprite("sprites/Balls1.png"),
                        ModAPI.LoadSprite("sprites/Balls2.png"),
                        ModAPI.LoadSprite("sprites/Balls3.png"),
                        ModAPI.LoadSprite("sprites/Balls4.png"),
                        ModAPI.LoadSprite("sprites/Balls6.png"),
                        ModAPI.LoadSprite("sprites/Balls7.png"),
                        ModAPI.LoadSprite("sprites/Balls9.png"),

                  };
             });

            ModAPIRegister(
                "Sport Ball",
                "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 2]",
                "3_1Ball",
                "Bowling Ball",
                "Old Blood Eye",
                "bols",
                (Instance) =>
            {
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/Football.png");
                GameObject.Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
                Instance.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                {
                        ModAPI.LoadSprite("sprites/Football.png"),
                        ModAPI.LoadSprite("sprites/Balls5.png"),
                        ModAPI.LoadSprite("sprites/Balls8.png"),
                        ModAPI.LoadSprite("sprites/ball_1.png"),
                        ModAPI.LoadSprite("sprites/ball_2.png"),
                        ModAPI.LoadSprite("sprites/ball_3.png"),
                        ModAPI.LoadSprite("sprites/ball_4.png"),

                 };
                var phys = Instance.GetOrAddComponent<PhysicalBehaviour>();
                var prop = ModAPI.FindPhysicalProperties("Soft");
                prop.Conducting = false;
                prop.Flammability = 0f;
                prop.Burnrate = 0f;
                phys.Properties = prop;
                var col = Instance.gameObject.AddComponent<CircleCollider2D>();
                PhysicsMaterial2D col2 = new PhysicsMaterial2D(); col2.bounciness = 0.7f; col2.friction = 0.1f; col.sharedMaterial = col2;
                Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.05f;
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.05f;


            });

            ModAPIRegister(
                 "Metal Hammer",
                 "From <color=yellow>[Old Blood Eye 2]",
                 "2_hammer_metal",
                 "Hammer",
                 "Old Blood Eye",
                 "metal_gear",
                 (Instance) =>
             {
                 BloodEye.Make_new_collider(Instance, ModAPI.LoadSprite("sprites/metaliciohameruso.png"), ModAPI.LoadSprite("sprites/ham_col.png", 10f));
                 var phys = Instance.GetOrAddComponent<PhysicalBehaviour>();
                 var prop = ModAPI.FindPhysicalProperties("Metal");
                 prop.Conducting = false;
                 prop.Flammability = 0f;
                 prop.Burnrate = 0f;
                 phys.Properties = prop;
                 Instance.AddComponent<GlowingHotMetalBehaviour>();
                 Instance.GetComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
                 Instance.GetComponent<PhysicalBehaviour>().InitialMass = 1.5f;
                 Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1.5f;
             });

            ModAPIRegister(
                "Electric Kettle",
                "From <color=yellow>[Blood Eye 4]",
                "3_z_kettle_elec",
                "Rod",
                "Old Blood Eye",
                "tea",
                (Instance) =>
            {
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/HehGoDrinkTea.png");
                GameObject.Destroy(Instance.GetComponent<BoxCollider2D>());
                Instance.AddComponent<BoxCollider2D>();
                Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.35f;
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.35f;
                FlaskBehaviour Container = Instance.AddComponent<FlaskBehaviour>();
                Container.Capacity = 14f;
            });

            ModAPIRegister(
                "Text Display",
                "From <color=yellow>[Old Blood Eye 1]",
                "5_monitor",
                "Text Display",
                "Old Blood Eye",
                "monitorkypitvnerekhtebesplatno",
                (Instance) =>
            {
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/monitorASIS.png");
            });


            ModAPIRegister(
                "Woowz11 <color=#545454>(Author)</color>",
                "Drawn by <color=green>Woowz11",
                "0_0human_author_1woowz11",
                "Human",
                "Old Blood Eye",
                "world_of_war_craft",
                (Instance) =>
            {
                var skin = ModAPI.LoadTexture("sprites/woowz_new.png");
                var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
                var bone = ModAPI.LoadTexture("sprites/Skala.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);
                Instance.GetOrAddComponent<MultipleSpriteHumanBehaviour>().person = person;
                Instance.GetComponent<MultipleSpriteHumanBehaviour>().Textures = new Texture2D[]
                {
                            ModAPI.LoadTexture("sprites/woowz_new.png"),
                            ModAPI.LoadTexture("sprites/woowz_new2.png"),
                            ModAPI.LoadTexture("sprites/woowz_new3.png"),
                };
                BloodEye.SetHumanHeight(Instance, 1.77f);
                BloodEye.SetHumanNewNeck(Instance);
            });

            ModAPIRegister(
                "Stielhandgranate",
                "From <color=yellow>[Old Blood Eye 1]",
                "6_grenate_hand",
                "Stielhandgranate",
                "Old Blood Eye",
                "germany",
                (Instance) =>
            {
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/gitler.png");
            });

            ModAPIRegister(
                "Zombie (Patient Zero)",
                "Drawn by <color=green>Woowz11",
                "0_0human_monster_0zombie",
                "Human",
                "Old Blood Eye",
                "gavaiskaya_pizza",
             (Instance) =>
            {
                var skin = ModAPI.LoadTexture("sprites/Man_zombie.png");
                var flesh = ModAPI.LoadTexture("sprites/Tomato_rat.png");
                var bone = ModAPI.LoadTexture("sprites/Skala_rat.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);

                for (int i = 0; i < person.Limbs.Length; i++)
                {
                    person.Limbs[i].gameObject.GetComponent<LimbBehaviour>().BloodLiquidType = "BLRAW_ZOMBIE_LIQUID";
                    person.Limbs[i].gameObject.GetComponent<SkinMaterialHandler>().RottenProgress = 0.25f;
                }
                BloodEye.SetHumanNewNeck(Instance);

            });

            ModAPIRegister(
                "Zombie",
                "Drawn by <color=green>Woowz11",
                "0_0human_monster_0zombie_long",
                "Human",
                "Old Blood Eye",
                "mamaaaaaaaaa",
             (Instance) =>
            {
                var skin = ModAPI.LoadTexture("sprites/zombie.png");
                var flesh = ModAPI.LoadTexture("sprites/Tomato_rat.png");
                var bone = ModAPI.LoadTexture("sprites/Skala_rat.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);

                for (int i = 0; i < person.Limbs.Length; i++)
                {
                    person.Limbs[i].gameObject.GetComponent<LimbBehaviour>().BloodLiquidType = "BLRAW_ZOMBIE_LIQUID";
                    person.Limbs[i].gameObject.GetComponent<SkinMaterialHandler>().RottenProgress = 0.25f;
                }

                Instance.GetOrAddComponent<MultipleSpriteHumanBehaviour>().person = person;
                Instance.GetComponent<MultipleSpriteHumanBehaviour>().Textures = new Texture2D[]
                {
                            ModAPI.LoadTexture("sprites/zombie.png"),
                            ModAPI.LoadTexture("sprites/zombie2.png"),
                };
                BloodEye.SetHumanNewNeck(Instance);

            });

            ModAPIRegister(
                "Mop",
                "Drawn by <color=green>Woowz11 <color=yellow>[Blood Eye 3]",
                "2_z_mop",
                "Baseball Bat",
                "Old Blood Eye",
                "swep",
                (Instance) =>
            {
                BloodEye.Make_new_collider(Instance, ModAPI.LoadSprite("sprites/swab.png"), ModAPI.LoadSprite("sprites/swep_swep_swep_swep.png", 10));
                Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.5f;
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.5f;
                Instance.GetOrAddComponent<SoapBehaviour>();
            });

        }

        public class BloodEye_CopyFix : MonoBehaviour { }

        #region LiquidSpreadAoEBehaviour
        public class BloodEye_LiquidSpreadAoEBehaviour : MonoBehaviour
        {
            private void Start()
            {
                this.Spread();
            }
            public GameObject col;

            void OnCollision(Collision collision)
            {
                col = collision.gameObject;
            }

            public void Spread()
            {
                if (this.SpreadOnStart)
                {
                    if (col != null)
                    {
                        Collider2D collider2D;
                        if (col.TryGetComponent<Collider2D>(out collider2D))
                        {
                            float amount = this.LiquidContainer.TotalLiquidAmount * this.AmountMultiplier / 3;

                            BloodContainer bloodContainer = null;
                            LimbBehaviour limbBehaviour = null;
                            if (collider2D.TryGetComponent<BloodContainer>(out bloodContainer) && (!this.LimbsOnly || collider2D.TryGetComponent<LimbBehaviour>(out limbBehaviour)))
                            {
                                Debug.Log(""+limbBehaviour.RoughClassification);
                                if (!this.LimbsOnly || (limbBehaviour.RoughClassification == LimbBehaviour.BodyPart.Head))
                                {
                                    foreach (KeyValuePair<Liquid, BloodContainer.RefFloat> keyValuePair in this.LiquidContainer.LiquidDistribution)
                                    {
                                        bloodContainer.AddLiquid(keyValuePair.Key, amount);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            [SkipSerialisation]
            public BloodContainer LiquidContainer;

            [SkipSerialisation]
            public float AmountMultiplier = 1f;

            [SkipSerialisation]
            public bool LimbsOnly;

            [SkipSerialisation]
            public bool SpreadOnStart;

            [SkipSerialisation]
            public float Range = 1f;

            [SkipSerialisation]
            public LayerMask Mask;

            private static readonly Collider2D[] results = new Collider2D[64];
        }
        #endregion

        #region DamagableMachineryBehaviour
        public class BloodEye_DamagableMachineryBehaviour : MonoBehaviour, Messages.IShot, Messages.ISlice, Messages.IOnFragmentHit, Messages.IBreak, Messages.IStabbed, Messages.IRepair
        {
            private void Awake()
            {
                this.initialHealth = this.Health;
                this.RandomOffset = new Vector4(UnityEngine.Random.value * 1000f, UnityEngine.Random.value * 1000f);
                this.SpriteRenderer = base.GetComponent<SpriteRenderer>();
                this.PhysicalBehaviour = base.GetComponent<PhysicalBehaviour>();
                this.originalMaterial = this.SpriteRenderer.sharedMaterial;
                this.brokenMachineMaterial = Resources.Load<Material>("Materials/BrokenMachine");
                if (!this.SparkPrefab)
                {
                    this.SparkPrefab = Resources.Load<GameObject>("Prefabs/BrokenElectronicsSpark");
                }
            }
            private void Start()
            {
                this.propertyBlock = new MaterialPropertyBlock();
                this.SpriteRenderer.GetPropertyBlock(this.propertyBlock);
                if (this.Destroyed)
                {
                    this.SetAsBroken();
                }
                List<ContextMenuButton> buttons = this.PhysicalBehaviour.ContextMenuOptions.Buttons;
                ContextMenuButton item = new ContextMenuButton("repairMachinery", "Repair", "Repair broken machinery", new UnityAction[]
                {
            delegate()
            {
                this.Health = this.initialHealth;
                this.ActOnRepair();
            }
                })
                {
                    Condition = (() => this.Destroyed && this.CanRepair)
                };
                buttons.Add(item);
                List<ContextMenuButton> buttons2 = this.PhysicalBehaviour.ContextMenuOptions.Buttons;
                item = new ContextMenuButton("shieldFromHeat", "Disable heat damage", "Disable machine heat damage", new UnityAction[]
                {
            delegate()
            {
                this.HeatShielded = true;
            }
                })
                {
                    Condition = (() => !this.Indestructible && !this.HeatShielded && !float.IsPositiveInfinity(this.TemperatureThreshold))
                };
                buttons2.Add(item);
                List<ContextMenuButton> buttons3 = this.PhysicalBehaviour.ContextMenuOptions.Buttons;
                item = new ContextMenuButton("unshieldFromHeat", "Enable heat damage", "Enable machine heat damage", new UnityAction[]
                {
            delegate()
            {
                this.HeatShielded = false;
            }
                })
                {
                    Condition = (() => !this.Indestructible && this.HeatShielded && !float.IsPositiveInfinity(this.TemperatureThreshold))
                };
                buttons3.Add(item);
                List<ContextMenuButton> buttons4 = this.PhysicalBehaviour.ContextMenuOptions.Buttons;
                item = new ContextMenuButton("machineryIndestructible", delegate ()
                {
                    if (!this.Indestructible)
                    {
                        return "Make indestructible";
                    }
                    return "Make destructible";
                }, "Toggle indestructibility", new UnityAction[]
                {
            delegate()
            {
                this.Indestructible = !this.Indestructible;
                if (this.Indestructible)
                {
                    this.Health = this.initialHealth;
                    this.ActOnRepair();
                }
            }
                })
                {
                    Condition = (() => this.IndestructibilityCanBeToggled)
                };
                buttons4.Add(item);
            }
            public void Shot(Shot shot)
            {
                if (this.Indestructible)
                {
                    return;
                }
                this.Health -= shot.damage * this.FirearmDamageMultiplier;
                this.ActOnDamage();
            }
            public void Stabbed(Stabbing stabbing)
            {
                if (this.Indestructible)
                {
                    return;
                }
                if (!stabbing.stabber.StabCausesWound)
                {
                    return;
                }
                this.Health -= this.StabDamageMultiplier;
                this.ActOnDamage();
            }
            public void OnFragmentHit(float force)
            {
                if (this.Indestructible)
                {
                    return;
                }
                this.Health -= force * this.ExplosionDamageMultiplier * 250f;
                this.ActOnDamage();
            }
            public void Break(Vector2 velocity)
            {
                if (this.Indestructible)
                {
                    return;
                }
                this.Health -= this.BreakDamage;
                this.ActOnDamage();
            }
            public void OnEMPHit()
            {
                if (this.Indestructible)
                {
                    return;
                }
                this.SetAsBroken();
                UnityEngine.Object.Instantiate<GameObject>(this.SparkPrefab, base.transform.position, Quaternion.identity);
            }
            public void BreakPermanently()
            {
                if (this.Indestructible)
                {
                    return;
                }
                this.OnEMPHit();
                this.CanRepair = false;
            }
            public void Slice()
            {
                if (this.Indestructible)
                {
                    return;
                }
                this.Health = 0f;
                this.ActOnDamage();
            }
            private void FixedUpdate()
            {
                if (this.Indestructible)
                {
                    return;
                }
                if (!this.HeatShielded && (this.PhysicalBehaviour.BurnProgress > this.FireDamageThreshold || this.PhysicalBehaviour.Temperature > this.TemperatureThreshold))
                {
                    this.Health = 0f;
                    this.ActOnDamage();
                }
                if (!this.Waterproof && (double)this.PhysicalBehaviour.Wetness > 0.95 && (double)UnityEngine.Random.value > 0.9)
                {
                    this.Health = 0f;
                    this.ActOnDamage();
                }
            }
            private void Update()
            {
                this.t += Time.deltaTime;
                if (this.Destroyed && this.PhysicalBehaviour.LocalColliderGridPoints.Length != 0 && this.t > 1f && this.SparkPrefab && UnityEngine.Random.value < 1E-05f)
                {
                    this.t = 0f;
                    Vector2 v = this.PhysicalBehaviour.LocalColliderGridPoints[UnityEngine.Random.Range(0, this.PhysicalBehaviour.LocalColliderGridPoints.Length)];
                    UnityEngine.Object.Instantiate<GameObject>(this.SparkPrefab, base.transform.TransformPoint(v), Quaternion.identity);
                }
            }
            private void ActOnDamage()
            {
                if (this.Health > 0f || this.Destroyed)
                {
                    return;
                }
                this.SetAsBroken();
                if (this.ExplodesOnBreak)
                {
                    ExplosionCreator.CreatePulseExplosion(base.transform.position, this.FragmentForce, this.ExplosionRange, false, true);
                }
                if (this.ExplosionPrefab)
                {
                    UnityEngine.Object.Instantiate<GameObject>(this.ExplosionPrefab, base.transform.position, Quaternion.identity);
                }
            }
            private void SetAsBroken()
            {
                this.Destroyed = true;
                this.Health = 0f;
                foreach (MonoBehaviour monoBehaviour in this.BehavioursToToggle)
                {
                    if (monoBehaviour)
                    {
                        monoBehaviour.enabled = false;
                    }
                }
                foreach (GameObject gameObject in this.GameObjectsToToggle)
                {
                    if (gameObject)
                    {
                        gameObject.SetActive(false);
                    }
                }
                this.SpriteRenderer.sharedMaterial = this.brokenMachineMaterial;
                this.propertyBlock.SetTexture(ShaderProperties.Get("_MainTex"), this.SpriteRenderer.sprite.texture);
                this.propertyBlock.SetVector(ShaderProperties.Get("_Offset"), this.RandomOffset);
                this.SpriteRenderer.SetPropertyBlock(this.propertyBlock);
                UnityEvent onDamaged = this.OnDamaged;
                if (onDamaged == null)
                {
                    return;
                }
                onDamaged.Invoke();
            }
            public void Repair()
            {
                if (!this.CanRepair)
                {
                    return;
                }
                this.PhysicalBehaviour.Temperature = Mathf.Min(this.PhysicalBehaviour.Temperature, this.TemperatureThreshold - 1f);
                this.Health += this.initialHealth / 4f;
                this.Health = Mathf.Clamp(this.Health, 0f, this.initialHealth);
                this.ActOnRepair();
            }
            private void ActOnRepair()
            {
                if (this.Health <= 0.001f)
                {
                    return;
                }
                this.PhysicalBehaviour.BurnProgress = 0f;
                this.Destroyed = false;
                this.SpriteRenderer.sharedMaterial = this.originalMaterial;
                MonoBehaviour[] behavioursToToggle = this.BehavioursToToggle;
                for (int i = 0; i < behavioursToToggle.Length; i++)
                {
                    behavioursToToggle[i].enabled = true;
                }
                GameObject[] gameObjectsToToggle = this.GameObjectsToToggle;
                for (int i = 0; i < gameObjectsToToggle.Length; i++)
                {
                    gameObjectsToToggle[i].SetActive(true);
                }
                UnityEvent onRepaired = this.OnRepaired;
                if (onRepaired == null)
                {
                    return;
                }
                onRepaired.Invoke();
            }
            public float FirearmDamageMultiplier;
            public float ExplosionDamageMultiplier;
            public float StabDamageMultiplier;
            public float BreakDamage;
            public bool ExplodesOnBreak;
            public bool Waterproof = true;
            public bool IndestructibilityCanBeToggled = true;
            public float FragmentForce = 0.02f;
            public float ExplosionRange = 5f;
            public float TemperatureThreshold = float.PositiveInfinity;
            [Range(0f, 1f)]
            public float FireDamageThreshold = 1f;
            [Space]
            public float Health = 10f;
            private float initialHealth;
            public bool CanRepair = true;
            public bool Destroyed;
            public bool Indestructible;
            [Space]
            [SkipSerialisation]
            public GameObject ExplosionPrefab;
            [HideInInspector]
            [SkipSerialisation]
            public Vector4 RandomOffset;
            [SkipSerialisation]
            [HideInInspector]
            public PhysicalBehaviour PhysicalBehaviour;
            [SkipSerialisation]
            private SpriteRenderer SpriteRenderer;
            [SkipSerialisation]
            public GameObject SparkPrefab;
            [SkipSerialisation]
            public MonoBehaviour[] BehavioursToToggle;
            [SkipSerialisation]
            public GameObject[] GameObjectsToToggle;
            [SkipSerialisation]
            public UnityEvent OnDamaged;
            [SkipSerialisation]
            public UnityEvent OnRepaired;
            [SkipSerialisation]
            private Material originalMaterial;
            [SkipSerialisation]
            private Material brokenMachineMaterial;
            [SkipSerialisation]
            private MaterialPropertyBlock propertyBlock;
            public bool HeatShielded;
            public const float SparkChancePerSecond = 1E-05f;
            private float t;
        }
        #endregion

        #region ProjectileLauncherBehaviour
        public class BloodEye_ProjectileLauncherBehaviour : MonoBehaviour, Messages.IUse
        {
            #region BloodEyeValues
            public bool ProjectileRandomSpritesIdLauncher = false;
            #endregion


            [SkipSerialisation]
            public event EventHandler<GameObject> OnLaunch;
            private void Awake()
            {
                this.rb = base.GetComponent<Rigidbody2D>();
                this.phys = base.GetComponent<PhysicalBehaviour>();
            }
            public void Use(ActivationPropagation activation)
            {
                if (base.enabled)
                {
                    this.automaticTimer = 0f;
                    this.Launch();
                }
            }
            private void Update()
            {
                if (this.phys.IsBeingUsedContinuously() && this.IsAutomatic)
                {
                    this.automaticTimer += Time.deltaTime;
                }
            }
            private void FixedUpdate()
            {
                if (this.IsAutomatic && this.automaticTimer > this.AutomaticInterval)
                {
                    this.automaticTimer = 0f;
                    this.Launch();
                }
            }
            public void Launch()
            {
                base.StartCoroutine(this.LaunchRoutine());
            }
            private IEnumerator LaunchRoutine()
            {
                yield return new WaitForFixedUpdate();
                Quaternion rotation = (base.transform.lossyScale.x < 0f) ? (Quaternion.Euler(0f, 0f, 180f) * base.transform.rotation) : base.transform.rotation;
                GameObject gameObject;
                PhysicalBehaviour component;
                if (this.projectileAsset)
                {
                    gameObject = UnityEngine.Object.Instantiate<GameObject>(this.projectileAsset.Prefab, this.GetBarrelPosition(), rotation);
                    component = gameObject.GetComponent<PhysicalBehaviour>();
                    component.SpawnSpawnParticles = false;
                    gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                    gameObject.AddComponent<TexturePackApplier>();
                    gameObject.AddComponent<SerialiseInstructions>().OriginalSpawnableAsset = this.projectileAsset;
                    gameObject.name = this.projectileAsset.name;
                    CatalogBehaviour.PerformMod(this.projectileAsset, gameObject);

                    if (ProjectileRandomSpritesIdLauncher)
                    {
                        gameObject.GetComponent<RandomSpriteBehaviour>().chosenIndex = this.gameObject.GetComponent<RandomSpriteBehaviour>().chosenIndex;
                        gameObject.GetComponent<RandomSpriteBehaviour>().SetSpriteToIndex();
                    }
                }
                else
                {
                    gameObject = UnityEngine.Object.Instantiate<GameObject>(this.projectilePrefab, this.GetBarrelPosition(), rotation);
                    component = gameObject.GetComponent<PhysicalBehaviour>();
                }
                if (this.ShouldPutProjectileInOtherLayer)
                {
                    gameObject.layer = this.LayerToPutProjectileOn;
                }
                EventHandler<GameObject> onLaunch = this.OnLaunch;
                if (onLaunch != null)
                {
                    onLaunch(this, gameObject);
                }
                if (component)
                {
                    if (component.SimulateTemperature && this.phys && this.phys.SimulateTemperature)
                    {
                        component.Temperature = this.phys.Temperature;
                    }
                    this.phys.GetComponentsInChildren<Collider2D>(BloodEye_ProjectileLauncherBehaviour.bufferA);
                    component.GetComponentsInChildren<Collider2D>(BloodEye_ProjectileLauncherBehaviour.bufferB);
                    foreach (Collider2D a in BloodEye_ProjectileLauncherBehaviour.bufferA)
                    {
                        foreach (Collider2D b in BloodEye_ProjectileLauncherBehaviour.bufferB)
                        {
                            IgnoreCollisionStackController.RequestIgnoreCollision(a, b);
                        }
                    }
                    component.rigidbody.AddForce(gameObject.transform.right * this.projectileLaunchStrength, ForceMode2D.Impulse);
                }
                this.rb.AddForce(-this.projectileLaunchStrength * this.recoilMultiplier * gameObject.transform.right, ForceMode2D.Impulse);
                if (this.RemoveLaunchedObjectsWithMe)
                {
                    this.linkedObjects.Add(gameObject);
                }
                AudioClip audioClip = this.launchSound ? this.launchSound : ((this.LaunchClips != null) ? this.LaunchClips.PickRandom<AudioClip>() : null);
                if (audioClip)
                {
                    if (this.launchAudioSource)
                    {
                        this.launchAudioSource.PlayOneShot(audioClip);
                    }
                    else
                    {
                        this.phys.PlayClipOnce(audioClip);
                    }
                }
                CameraShakeBehaviour.main.Shake(this.ScreenShake, base.transform.position, 1f);
                if (this.muzzleFlashPrefab)
                {
                    if (this.muzzleFlashPrefab.CompareTag("Poolable"))
                    {
                        GameObject gameObject2 = PoolGenerator.Instance.RequestPrefab(this.muzzleFlashPrefab, this.GetBarrelPosition());
                        if (gameObject2)
                        {
                            gameObject2.transform.right = this.GetBarrelDirection();
                        }
                    }
                    else
                    {
                        UnityEngine.Object.Instantiate<GameObject>(this.muzzleFlashPrefab, this.GetBarrelPosition(), base.transform.rotation).transform.right = this.GetBarrelDirection();
                    }
                }
                yield break;
            }
            public Vector2 GetBarrelPosition()
            {
                return base.transform.TransformPoint(this.barrelPosition);
            }
            public Vector2 GetBarrelDirection()
            {
                return base.transform.TransformDirection(this.barrelDirection) * base.transform.localScale.x;
            }
            private void OnDestroy()
            {
                foreach (UnityEngine.Object obj in this.linkedObjects)
                {
                    UnityEngine.Object.Destroy(obj);
                }
            }
            public Vector2 barrelPosition;
            public Vector2 barrelDirection;
            [SkipSerialisation]
            public GameObject projectilePrefab;
            [SkipSerialisation]
            public GameObject muzzleFlashPrefab;
            [SkipSerialisation]
            public SpawnableAsset projectileAsset;
            public bool IsAutomatic;
            public float AutomaticInterval;
            public float projectileLaunchStrength;
            public float recoilMultiplier = 1f;
            [SkipSerialisation]
            public AudioClip launchSound;
            [SkipSerialisation]
            public AudioClip[] LaunchClips;
            [SkipSerialisation]
            public AudioSource launchAudioSource;
            public float ScreenShake;
            public bool ShouldPutProjectileInOtherLayer;
            public int LayerToPutProjectileOn = -1;
            public bool RemoveLaunchedObjectsWithMe;
            private readonly HashSet<UnityEngine.Object> linkedObjects = new HashSet<UnityEngine.Object>();
            private Rigidbody2D rb;
            private PhysicalBehaviour phys;
            private float automaticTimer;
            private static readonly List<Collider2D> bufferA = new List<Collider2D>(8);
            private static readonly List<Collider2D> bufferB = new List<Collider2D>(8);
        }
        #endregion

        public struct BloodEye
        {

            /*public static void SetValue(string variableName, object newValue, Component component)
            {*/
            /*Copyright by Morzzic © 2021.*/
            /* var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
             FieldInfo field = component.GetType().GetFields(flags).FirstOrDefault((FieldInfo f) => f.Name == variableName);
             if (field == null)
             {
                 Debug.LogError("variable not found");
                 return;
             }
             field.SetValue(component, newValue);
             ModAPI.Notify("success!");
         }
         public static void SetValueScript(string variableName, object newValue, Type component)
         {*/
            /*Copyright by Morzzic © 2021.*/
            /* var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
             FieldInfo field = component.GetFields(flags).FirstOrDefault((FieldInfo f) => f.Name == variableName);
             if (field == null)
             {
                 Debug.LogError("variable not found");
                 return;
             }
             field.SetValue(component, newValue);
             ModAPI.Notify("success!");
         }
         public static object GetValue(string fieldName, Component component)
         {*/
            /*Copyright by Morzzic © 2021.*/
            /* var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
             var field = component.GetType().GetFields(flags).FirstOrDefault((FieldInfo f) => f.Name == fieldName);
             var result = field.GetValue(component);
             return result;
         }*/

            public static void SetHumanNewNeck(GameObject human)
            {
                var joint = human.transform.Find("Head").gameObject.GetComponent<HingeJoint2D>();
                joint.autoConfigureConnectedAnchor = false;
                joint.connectedAnchor = new Vector2(joint.connectedAnchor.x, 0.1f);
            }

            public static void SetHumanHeight(GameObject human, float height)
            {
                var person = human.GetOrAddComponent<PersonBehaviour>();
                person.RandomisedSize = false;
                Vector2 size = Vector2.one;
                if (human.transform.localScale.x < 0)
                {
                    size = new Vector2(-1, 1);
                }
                human.transform.localScale = size * height / (2f * 0.82397f);
            }
            public static void Set_Sprite(GameObject obj, Sprite sprite)
            {
                obj.GetComponent<SpriteRenderer>().sprite = sprite;
            }
            public static void Set_BloodEye_People_Sprites(GameObject Instance, string PeopleSprites)
            {
                #region Limbs
                GameObject Head = Instance.transform.Find("Head").gameObject;
                GameObject Body = Instance.transform.Find("Body").gameObject;
                GameObject Leg_R = Instance.transform.Find("FrontLeg").gameObject;
                GameObject Leg_L = Instance.transform.Find("BackLeg").gameObject;
                GameObject Arm_R = Instance.transform.Find("FrontArm").gameObject;
                GameObject Arm_L = Instance.transform.Find("BackArm").gameObject;

                GameObject Body_Top = Body.transform.Find("UpperBody").gameObject;
                GameObject Body_Middle = Body.transform.Find("MiddleBody").gameObject;
                GameObject Body_Bottom = Body.transform.Find("LowerBody").gameObject;

                GameObject Leg_R_Top = Leg_R.transform.Find("UpperLegFront").gameObject;
                GameObject Leg_R_Middle = Leg_R.transform.Find("LowerLegFront").gameObject;
                GameObject Leg_R_Bottom = Leg_R.transform.Find("FootFront").gameObject;

                GameObject Leg_L_Top = Leg_L.transform.Find("UpperLeg").gameObject;
                GameObject Leg_L_Middle = Leg_L.transform.Find("LowerLeg").gameObject;
                GameObject Leg_L_Bottom = Leg_L.transform.Find("Foot").gameObject;

                GameObject Arm_R_Top = Arm_R.transform.Find("UpperArmFront").gameObject;
                GameObject Arm_R_Middle = Arm_R.transform.Find("LowerArmFront").gameObject;
                GameObject Arm_R_Bottom = null;

                GameObject Arm_L_Top = Arm_L.transform.Find("UpperArm").gameObject;
                GameObject Arm_L_Middle = Arm_L.transform.Find("LowerArm").gameObject;
                GameObject Arm_L_Bottom = null;
                #endregion

                #region Sprites
                Sprite Head_sprite = ModAPI.LoadSprite("sprites/new/human/" + PeopleSprites + "_head.png");
                Sprite Body_Top_sprite = ModAPI.LoadSprite("sprites/new/human/" + PeopleSprites + "_body_top.png");
                Sprite Body_Middle_sprite = ModAPI.LoadSprite("sprites/new/human/" + PeopleSprites + "_body_middle.png");
                Sprite Body_Bottom_sprite = ModAPI.LoadSprite("sprites/new/human/" + PeopleSprites + "_body_bottom.png");
                Sprite Leg_Top_sprite = ModAPI.LoadSprite("sprites/new/human/" + PeopleSprites + "_leg_top.png");
                Sprite Leg_Middle_sprite = ModAPI.LoadSprite("sprites/new/human/" + PeopleSprites + "_leg_middle.png");
                Sprite Leg_Bottom_sprite = ModAPI.LoadSprite("sprites/new/human/" + PeopleSprites + "_leg_bottom.png");
                Sprite Arm_Top_sprite = ModAPI.LoadSprite("sprites/new/human/" + PeopleSprites + "_arm_top.png");
                Sprite Arm_Middle_sprite = ModAPI.LoadSprite("sprites/new/human/" + PeopleSprites + "_arm_middle.png");
                Sprite Arm_Bottom_sprite = ModAPI.LoadSprite("sprites/new/human/" + PeopleSprites + "_arm_bottom.png");
                Sprite Arm_Top_Back_sprite = ModAPI.LoadSprite("sprites/new/human/" + PeopleSprites + "_arm_top_back.png");
                Sprite Arm_Middle_Back_sprite = ModAPI.LoadSprite("sprites/new/human/" + PeopleSprites + "_arm_middle_back.png");
                Sprite Arm_Bottom_Back_sprite = ModAPI.LoadSprite("sprites/new/human/" + PeopleSprites + "_arm_bottom_back.png");
                #endregion

                Set_Sprite(Head, Head_sprite);
                Set_Sprite(Body_Top, Body_Top_sprite);
                Set_Sprite(Body_Middle, Body_Middle_sprite);
                Set_Sprite(Body_Bottom, Body_Bottom_sprite);
                Set_Sprite(Leg_L_Top, Leg_Top_sprite);
                Set_Sprite(Leg_L_Middle, Leg_Middle_sprite);
                Set_Sprite(Leg_L_Bottom, Leg_Bottom_sprite);
                Set_Sprite(Leg_R_Top, Leg_Top_sprite);
                Set_Sprite(Leg_R_Middle, Leg_Middle_sprite);
                Set_Sprite(Leg_R_Bottom, Leg_Bottom_sprite);
                Set_Sprite(Arm_L_Top, Arm_Top_Back_sprite);
                Set_Sprite(Arm_L_Middle, Arm_Middle_Back_sprite);
                //Set_Sprite(Arm_L_Bottom,Arm_Bottom_Back_sprite);
                Set_Sprite(Arm_R_Top, Arm_Top_sprite);
                Set_Sprite(Arm_R_Middle, Arm_Middle_sprite);
                // Set_Sprite(Arm_R_Bottom,Arm_Bottom_sprite);

            }
            public static void Make_BloodEye_People(GameObject Instance, string PeopleSprites)
            {
                PersonBehaviour P = Instance.GetComponent<PersonBehaviour>();

                #region Limbs
                GameObject Head = Instance.transform.Find("Head").gameObject;
                GameObject Body = Instance.transform.Find("Body").gameObject;
                GameObject Leg_R = Instance.transform.Find("FrontLeg").gameObject;
                GameObject Leg_L = Instance.transform.Find("BackLeg").gameObject;
                GameObject Arm_R = Instance.transform.Find("FrontArm").gameObject;
                GameObject Arm_L = Instance.transform.Find("BackArm").gameObject;

                GameObject Body_Top = Body.transform.Find("UpperBody").gameObject;
                GameObject Body_Middle = Body.transform.Find("MiddleBody").gameObject;
                GameObject Body_Bottom = Body.transform.Find("LowerBody").gameObject;

                GameObject Leg_R_Top = Leg_R.transform.Find("UpperLegFront").gameObject;
                GameObject Leg_R_Middle = Leg_R.transform.Find("LowerLegFront").gameObject;
                GameObject Leg_R_Bottom = Leg_R.transform.Find("FootFront").gameObject;

                GameObject Leg_L_Top = Leg_L.transform.Find("UpperLeg").gameObject;
                GameObject Leg_L_Middle = Leg_L.transform.Find("LowerLeg").gameObject;
                GameObject Leg_L_Bottom = Leg_L.transform.Find("Foot").gameObject;

                GameObject Arm_R_Top = Arm_R.transform.Find("UpperArmFront").gameObject;
                GameObject Arm_R_Middle = Arm_R.transform.Find("LowerArmFront").gameObject;
                GameObject Arm_R_Bottom = null;

                GameObject Arm_L_Top = Arm_L.transform.Find("UpperArm").gameObject;
                GameObject Arm_L_Middle = Arm_L.transform.Find("LowerArm").gameObject;
                GameObject Arm_L_Bottom = null;
                #endregion

                Set_BloodEye_People_Sprites(Instance, PeopleSprites);

            }

            public static void Make_new_collider(GameObject GO, Sprite orig, Sprite Collider)
            {
                GO.GetComponent<SpriteRenderer>().sprite = Collider;
                foreach (var OneCollider in GO.GetComponents<Collider2D>())
                {
                    UnityEngine.Object.Destroy(OneCollider);
                }
                GO.FixColliders();
                GO.GetComponent<SpriteRenderer>().sprite = orig;
            }
            public static void Replace_LiquidSpreadAoEBehaviour(LiquidSpreadAoEBehaviour LSB)
            {
                GameObject Instance = LSB.gameObject;
                BloodEye_LiquidSpreadAoEBehaviour B_LSB = Instance.GetOrAddComponent<BloodEye_LiquidSpreadAoEBehaviour>();
                B_LSB.LiquidContainer = LSB.LiquidContainer;
                B_LSB.AmountMultiplier = LSB.AmountMultiplier;
                B_LSB.LimbsOnly = LSB.LimbsOnly;
                B_LSB.SpreadOnStart = LSB.SpreadOnStart;
                B_LSB.Range = LSB.Range;
                B_LSB.Mask = LSB.Mask;
                UnityEngine.Object.Destroy(LSB);
            }
            public static void Replace_DamagableMachineryBehaviour(DamagableMachineryBehaviour DMB)
            {
                GameObject Instance = DMB.gameObject;
                BloodEye_DamagableMachineryBehaviour B_DMB = Instance.GetOrAddComponent<BloodEye_DamagableMachineryBehaviour>();
                B_DMB.BehavioursToToggle = DMB.BehavioursToToggle;
                B_DMB.BreakDamage = DMB.BreakDamage;
                B_DMB.CanRepair = DMB.CanRepair;
                B_DMB.ExplodesOnBreak = DMB.ExplodesOnBreak;
                B_DMB.ExplosionDamageMultiplier = DMB.ExplosionDamageMultiplier;
                B_DMB.ExplosionPrefab = DMB.ExplosionPrefab;
                B_DMB.ExplosionRange = DMB.ExplosionRange;
                B_DMB.FirearmDamageMultiplier = DMB.FirearmDamageMultiplier;
                B_DMB.FireDamageThreshold = DMB.FireDamageThreshold;
                B_DMB.FragmentForce = DMB.FragmentForce;
                B_DMB.GameObjectsToToggle = DMB.GameObjectsToToggle;
                B_DMB.Health = DMB.Health;
                B_DMB.HeatShielded = DMB.HeatShielded;
                B_DMB.IndestructibilityCanBeToggled = DMB.IndestructibilityCanBeToggled;
                B_DMB.Indestructible = DMB.Indestructible;
                B_DMB.OnDamaged = DMB.OnDamaged;
                B_DMB.OnRepaired = DMB.OnRepaired;
                B_DMB.PhysicalBehaviour = DMB.PhysicalBehaviour;
                B_DMB.RandomOffset = DMB.RandomOffset;
                B_DMB.SparkPrefab = DMB.SparkPrefab;
                B_DMB.StabDamageMultiplier = DMB.StabDamageMultiplier;
                B_DMB.TemperatureThreshold = DMB.TemperatureThreshold;
                B_DMB.Waterproof = DMB.Waterproof;
                UnityEngine.Object.Destroy(DMB);
            }
            public static void Replace_ProjectileLauncherBehaviour(ProjectileLauncherBehaviour PLB)
            {
                GameObject Instance = PLB.gameObject;
                BloodEye_ProjectileLauncherBehaviour B_PLB = Instance.GetOrAddComponent<BloodEye_ProjectileLauncherBehaviour>();
                B_PLB.barrelDirection = PLB.barrelDirection;
                B_PLB.AutomaticInterval = PLB.AutomaticInterval;
                B_PLB.barrelPosition = PLB.barrelPosition;
                B_PLB.IsAutomatic = PLB.IsAutomatic;
                B_PLB.launchAudioSource = PLB.launchAudioSource;
                B_PLB.LaunchClips = PLB.LaunchClips;
                B_PLB.launchSound = PLB.launchSound;
                B_PLB.LayerToPutProjectileOn = PLB.LayerToPutProjectileOn;
                B_PLB.muzzleFlashPrefab = PLB.muzzleFlashPrefab;
                B_PLB.projectileAsset = PLB.projectileAsset;
                B_PLB.projectileLaunchStrength = PLB.projectileLaunchStrength;
                B_PLB.projectilePrefab = PLB.projectilePrefab;
                B_PLB.recoilMultiplier = PLB.recoilMultiplier;
                B_PLB.RemoveLaunchedObjectsWithMe = PLB.RemoveLaunchedObjectsWithMe;
                B_PLB.ScreenShake = PLB.ScreenShake;
                B_PLB.ShouldPutProjectileInOtherLayer = PLB.ShouldPutProjectileInOtherLayer;
                UnityEngine.Object.Destroy(PLB);
            }
        }

        #region Potions
        public class BloodEye_Syringe : SyringeBehaviour
        {
            public string L_ID = "";
            public override string GetLiquidID()
            {
                return L_ID;
            }
        }

        public class BloodEye_L_Water : Blood
        {
            public string ID = "BLRAW_WATER";
            public string Name = "Water";
            public Color color = new Color32(50, 101, 114, 128);

            public override void OnEnterContainer(BloodContainer container)
            {
            }

            public override void OnExitContainer(BloodContainer container)
            {
            }

            public override void OnEnterLimb(LimbBehaviour limb)
            {
            }

            public override void OnUpdate(BloodContainer container)
            {
                CirculationBehaviour circulationBehaviour = container as CirculationBehaviour;
                if (circulationBehaviour != null && circulationBehaviour.Limb.SpeciesIdentity == "Android" && UnityEngine.Random.value > 0.97f)
                {
                    circulationBehaviour.Limb.PhysicalBehaviour.Charge += 10f;
                }
            }

            public BloodEye_L_Water() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_L_Zombie : Blood
        {
            public string ID = "BLRAW_ZOMBIE_LIQUID";
            public string Name = "Zombie Liqud";
            public Color color = new Color32(81, 52, 42, 255);

            public override void OnEnterContainer(BloodContainer container)
            {
            }

            public override void OnExitContainer(BloodContainer container)
            {
            }

            public override void OnEnterLimb(LimbBehaviour limb)
            {

            }

            public override void OnUpdate(BloodContainer container)
            {
                CirculationBehaviour circulationBehaviour = container as CirculationBehaviour;
                if (circulationBehaviour != null)
                {
                    var limb = circulationBehaviour.Limb;
                    if (limb.SpeciesIdentity == "Human")
                    {
                        if (limb.Person.Braindead == false)
                        {
                            limb.IsZombie = true;
                            limb.Health = limb.InitialHealth;
                            limb.Numbness = 0f;
                            float amount = circulationBehaviour.GetAmount(Liquid.GetLiquid(ID));
                            if (amount < 0.1f)
                            {
                                circulationBehaviour.AddLiquid(Liquid.GetLiquid(ID), 1f - amount);
                            }
                            circulationBehaviour.BloodFlow = 1f;
                            circulationBehaviour.BleedingRate = 0f;

                            if (limb.RoughClassification == LimbBehaviour.BodyPart.Head)
                            {


                                if (UnityEngine.Random.Range(0, 100) < 90)
                                {
                                    limb.Person.ShockLevel = 0f;
                                }
                                else
                                {
                                    limb.Person.ShockLevel = 0.25f;
                                }
                                if (UnityEngine.Random.Range(0, 100) < 90)
                                {
                                    limb.Person.Consciousness = 1f;
                                }
                                else
                                {
                                    limb.Person.Consciousness = 0.5f;
                                }
                                if (UnityEngine.Random.Range(0, 100) < 90)
                                {
                                    limb.Person.AdrenalineLevel = 1f;
                                }
                                else
                                {
                                    limb.Person.AdrenalineLevel = 0f;
                                }
                                if (UnityEngine.Random.Range(0, 100) < 90)
                                {
                                    limb.Person.PainLevel = 0f;
                                }
                                else
                                {
                                    limb.Person.PainLevel = 0.5f;
                                }


                            }
                            limb.RegenerationSpeed = 1f;
                            circulationBehaviour.StabWoundCount = 0;
                            if (limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress > 0.25f)
                            {
                                limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress -= 0.1f;
                            }
                            PhysicalBehaviour p = container.gameObject.GetComponent<PhysicalBehaviour>();
                            if (p.Temperature < 42f)
                            {
                                p.Temperature = p.Temperature + 10f;
                            }
                        }
                    }
                }
            }

            public BloodEye_L_Zombie() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class CreateOutline_BloodEye : MonoBehaviour
        {
            public Sprite AfterOutlineTexture = null;
            private void Start()
            {
                this.gameObject.GetComponent<SpriteRenderer>().sprite = AfterOutlineTexture;
                GameObject.Destroy(this);
            }
        }

        public class BloodEye_L_Saline : Blood
        {
            public string ID = "BLRAW_SALINE";
            public string Name = "Saline";
            public Color color = new Color32(226, 226, 226, 20);

            public override void OnEnterContainer(BloodContainer container)
            {
            }

            public override void OnExitContainer(BloodContainer container)
            {
            }

            public override void OnEnterLimb(LimbBehaviour limb)
            {
            }

            public override void OnUpdate(BloodContainer container)
            {

            }

            public BloodEye_L_Saline() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_L_Nitrogen : Blood
        {
            public string ID = "BLRAW_NITROGEN_LIQUID";
            public string Name = "Liquid Nitrogen";
            public Color color = new Color32(221, 213, 229, 58);
            public BloodEye_L_Nitrogen() { this.Color = color; }

            public override void OnEnterContainer(BloodContainer container)
            {
            }

            public override void OnExitContainer(BloodContainer container)
            {
            }

            public override void OnEnterLimb(LimbBehaviour limb)
            {
            }

            public override void OnUpdate(BloodContainer container)
            {
                if (container.LiquidDistribution.Count <= 1)
                {
                    container.RemoveLiquid(Liquid.GetLiquid(ID), 0.02f);
                }
                else
                {
                    container.RemoveLiquid(Liquid.GetLiquid(ID), 0.5f);
                }
                PhysicalBehaviour p = container.gameObject.GetComponent<PhysicalBehaviour>();
                if (p.Temperature > -195.75f)
                {
                    p.Temperature = p.Temperature - 25f;
                }
            }

            public override string GetDisplayName() { return Name; }
        }
        #endregion
    }

    public class MSHB_Detail : MonoBehaviour
    {
        public PersonBehaviour person;
        public MultipleSpriteHumanBehaviour MSHB;
        private void Start()
        {
            List<ContextMenuButton> buttons = this.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons;
            ContextMenuButton item = new ContextMenuButton("nextSkin_MSHB", "Next texture", "Switches to the next texture", new UnityAction[]
    {
            delegate()
            {
                MSHB.TextureCount(true);
                MSHB.UpdateTexture();
            }
    })
            {
                LabelWhenMultipleAreSelected = "Next texture"
            };
            buttons.Add(item);
            List<ContextMenuButton> buttons2 = this.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons;
            item = new ContextMenuButton("previousSkin_MSHB", "Previous texture", "Switches to the previous texture", new UnityAction[]
            {
            delegate()
            {
                MSHB.TextureCount(false);
                MSHB.UpdateTexture();
            }
            })
            {
                LabelWhenMultipleAreSelected = "Previous texture"
            };
            buttons2.Add(item);
        }
    }

    public class MultipleSpriteHumanBehaviour : MonoBehaviour
    {
        public Texture2D[] Textures = new Texture2D[0];
        public int texture_count = 0;
        public PersonBehaviour person;

        void Start()
        {
            texture_count = UnityEngine.Random.Range(0, Textures.Length);
            for (int i = 0; i < person.Limbs.Length; i++)
            {
                SetTexture(person.Limbs[i].gameObject);
            }
            UpdateTexture();


        }

        public void TextureCount(bool add)
        {
            if (add)
            {
                texture_count++;
                if (texture_count > (Textures.Length - 1))
                {
                    texture_count = 0;
                }
            }
            else
            {
                texture_count--;
                if (texture_count < 0)
                {
                    texture_count = (Textures.Length - 1);
                }
            }
        }

        public void UpdateTexture()
        {
            var person = this.gameObject.GetOrAddComponent<PersonBehaviour>();

            person.SetBodyTextures(Textures[texture_count]);
        }

        public void SetTexture(GameObject limb)
        {
            var m = limb.AddComponent<MSHB_Detail>();
            m.MSHB = this;
            m.person = person;
        }
    }

}
