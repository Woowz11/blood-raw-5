#region Usings
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
#endregion

namespace Bloodraw
{
    public class BloodEyeCustomLiquidPropeties
    {
        public string BottleTexture = "botlana";
        public PhysicalProperties BottleMaterial = ModAPI.FindPhysicalProperties("Plastic");
        public Vector2 BottleBorders = new Vector2(0.17f, 0.5f);
        public Vector2 LocalPositionLiquidBottle = new Vector2(0, -0.0567f);
    }

    public static class Bloodraw
    {
        public static Type GetScriptFromDLL(string Path, string Class)
        {
            Path = ModAPI.Metadata.MetaLocation + "\\dll\\" + Path + ".dll";
            return (Type)Assembly.LoadFile(Path).GetType(Class);
        }

        [Obsolete]
        private static void OnDisable()
        {
            Debug.Log("TEST");
        }

        [Obsolete]
        public static void OnLoad()
        {
            Debug.Log("BLOOD RAW 5 LOADED!");
            string Path = @"Mods\\WOOWZ11\\BloodRaw5";
            if (!Directory.Exists(Path))
            {
                Directory.CreateDirectory(Path);
            }
            if (Directory.Exists(Path))
            {
                string result = "Blood-Raw-V-Config";
                string perenos = Environment.NewLine;
                result = result + perenos + "Last Change [" + DateTime.Now.TimeOfDay + " (" + DateTime.Now.Date + ")]";

                System.IO.File.WriteAllText(Path + "\\config.txt", result);
            }
            OnLoad_Start();
        }
        private static string ModPrefix = " <color=#FF2100>-BR5</color>";

        public static void ModAPIRegister(string Item_name = "New Mod Item", string Description = "", string ID = "", string OriginalItem = "Brick", string Category = "Old Blood Eye", string Item_icon = "error", Action<GameObject> AfterSpawn_ = null)
        {
            Color LiquidColor = Color.black;
            bool haveRandom = false;
            GameObject newGameObject = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable(OriginalItem).Prefab);
            newGameObject.name = Item_name + "_ICON_CHECK";
            AfterSpawn_?.Invoke(newGameObject);
            newGameObject.GetOrAddComponent<BloodEye_Tag>();

            if (newGameObject.GetComponent<MultipleSpriteHumanBehaviour>() != null || newGameObject.GetComponent<RandomSpriteBehaviour>() != null) { haveRandom = true; }


            if (newGameObject.GetComponent<BloodEye_Tag>().HaveLiquidForIcon == true)
            {
                LiquidColor = newGameObject.GetComponent<BloodContainer>().GetComputedColor();

                if (LiquidColor.r == 0 && LiquidColor.g == 0 && LiquidColor.b == 0 && newGameObject.GetComponent<BloodEye_PointLiquidTransferBehaviour>() == null)
                {
                    Liquid StartLiquid = null;
                    if (newGameObject.GetComponent<FlaskBehaviour>() != null)
                    {
                        if (newGameObject.GetComponent<FlaskBehaviour>().StartLiquid.LiquidID != "0")
                        {
                            StartLiquid = Liquid.GetLiquid(newGameObject.GetComponent<FlaskBehaviour>().StartLiquid.LiquidID);
                        }
                    }
                    if (newGameObject.GetComponent<BloodEye_Syringe>() != null)
                    {
                        if (newGameObject.GetComponent<BloodEye_Syringe>().L_ID != "")
                        {
                            StartLiquid = Liquid.GetLiquid(newGameObject.GetComponent<BloodEye_Syringe>().L_ID);
                        }
                    }
                    if (StartLiquid != null)
                    {
                        LiquidColor = StartLiquid.Color;
                    }
                }
            }

            List<GameObject> z = new List<GameObject>();
            for (int i = 0; i < newGameObject.transform.childCount; i++)
            {
                z.Add(newGameObject.transform.GetChild(i).gameObject);
            }
            for (int i = 0; i < z.Count; i++)
            {
                UnityEngine.Object.Destroy(z[i]);
            }
            if (newGameObject.GetComponent<FirearmBehaviour>() != null)
            {
                newGameObject.GetComponent<FirearmBehaviour>().BallisticsEmitter = new BallisticsEmitter(newGameObject.GetComponent<FirearmBehaviour>(), newGameObject.GetComponent<FirearmBehaviour>().Cartridge);
            }
            UnityEngine.Object.Destroy(newGameObject);

            ModAPI.Register(new Modification()
            {
                NameOverride = GetModItemNameResult(Item_name),
                DescriptionOverride = Description + "</color><alpha=#00>\n\n\n",
                NameToOrderByOverride = "BloodRawV_" + ID,
                OriginalItem = ModAPI.FindSpawnable(OriginalItem),
                CategoryOverride = ModAPI.FindCategory(Category),
                ThumbnailOverride = LoadSprite_ITEM_ICON("sprites/icon/" + Item_icon + ".png", haveRandom, LiquidColor),
                AfterSpawn = (Instance) =>
                {
                    AfterSpawn_?.Invoke(Instance);
                    if (Instance.GetComponent<PersonBehaviour>() == null)
                    {
                        Instance.GetOrAddComponent<BloodEye_Tag>();
                    }
                    else
                    {
                        foreach (LimbBehaviour limb in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                            if (limb.RoughClassification == LimbBehaviour.BodyPart.Arms)
                            {
                                limb.gameObject.GetOrAddComponent<BloodEye_ArmToucherHuman>();
                            }
                        }
                        for (int i = 0; i < Instance.GetComponent<PersonBehaviour>().Limbs.Length; i++)
                        {
                            Instance.GetComponent<PersonBehaviour>().Limbs[i].gameObject.GetOrAddComponent<BloodEye_Tag>();
                            if (Instance.GetComponent<PersonBehaviour>().Limbs[i].GetComponent<HingeJoint2D>() != null)
                            {
                                Instance.GetComponent<PersonBehaviour>().Limbs[i].gameObject.GetOrAddComponent<BloodEye_AutoLimbReposition>();
                            }
                        }
                    }
                }
            });
        }

        public static Sprite LoadSprite_ITEM_ICON(string path, bool rndTextures, Color Liquid_col)
        {
            Sprite result;
            if (ModAPI.LoadSprite(path) == null)
            {
                result = ModAPI.LoadSprite("sprites/icon/no_icon.png");
            }
            else
            {
                Sprite loaded = ModAPI.LoadSprite(path);
                Texture2D Background = new Texture2D(loaded.texture.width, loaded.texture.height);

                for (int y = 0; y < Background.height; y++)
                {
                    for (int x = 0; x < Background.width; x++)
                    {
                        Background.SetPixel(x, y, new Color(Liquid_col.r, Liquid_col.g, Liquid_col.b, 1));
                    }
                }
                Background.Apply();
                Background.filterMode = FilterMode.Point;

                result = Sprite.Create(Background, new Rect(0, 0, Background.width, Background.height), new Vector2(0.5f, 0.5f), ModAPI.PixelSize);
                result.name = loaded.name;
                result = BloodEye.AddOverlayTexture(result, loaded);

                result = BloodEye.AddOverlayTexture(result, ModAPI.LoadSprite("sprites/icon/overlay.png"));
                if (rndTextures)
                {
                    result = BloodEye.AddOverlayTexture(result, ModAPI.LoadSprite("sprites/icon/random.png"));
                }
            }
            return result;
        }

        public static void CreateNewLiquidMix(string a, string b, string result, float speed = 0.1f)
        {
            List<LiquidMixInstructions> mixInstructions = LiquidMixingController.MixInstructions;
            LiquidMixInstructions liquidMixInstructions = new LiquidMixInstructions(Liquid.GetLiquid(a), Liquid.GetLiquid(b), Liquid.GetLiquid(result), speed);
            liquidMixInstructions.ContainerFilter = ((BloodContainer c) => !(c is CirculationBehaviour));
            mixInstructions.Add(liquidMixInstructions);
        }
        public static void CreateNewLiquidMix(string a, string b, string c, string result, float speed = 0.01f)
        {
            List<LiquidMixInstructions> mixInstructions = LiquidMixingController.MixInstructions;
            LiquidMixInstructions liquidMixInstructions = new LiquidMixInstructions(Liquid.GetLiquid(a), Liquid.GetLiquid(b), Liquid.GetLiquid(c), Liquid.GetLiquid(result), speed);
            liquidMixInstructions.ContainerFilter = ((BloodContainer d) => !(d is CirculationBehaviour));
            mixInstructions.Add(liquidMixInstructions);
        }


        public static void Register_Instance_Jar(GameObject Instance, string LiquidID = "Empty", BloodEyeCustomLiquidPropeties BECLP = null)
        {
            if (BECLP == null)
            {
                BECLP = new BloodEyeCustomLiquidPropeties();
            }
            if (LiquidID != "Empty")
            {
                GameObject.Destroy(Instance.transform.Find("liquid").gameObject.GetComponent<SortingLayerChild>());
                Instance.GetComponent<FlaskBehaviour>().StartLiquid.LiquidID = LiquidID;
                Instance.GetOrAddComponent<BloodEye_Tag>().HaveLiquidForIcon = true;
            }
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/packet_outline.png");
            Instance.AddComponent<CreateOutline_BloodEye>().AfterOutlineTexture = ModAPI.LoadSprite("sprites/packet.png");
            Instance.GetComponent<SpriteRenderer>().sortingOrder = 2;
            var phys = Instance.GetComponent<PhysicalBehaviour>();
            var prop = ModAPI.FindPhysicalProperties("Plastic");
            phys.Properties = prop;
            BloodEye.AddLiquidContainerLeakingBehaviour(Instance, PointLiquidTransferBehaviourSaved);

        }
        public static void Register_Instance_Syringe(GameObject Instance, string LiquidID = "Empty", bool Finite = true, BloodEyeCustomLiquidPropeties BECLP = null)
        {
            if (BECLP == null)
            {
                BECLP = new BloodEyeCustomLiquidPropeties();
            }
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/a.png");
            UnityEngine.Object.Destroy(Instance.GetComponent<EmptySyringe>());
            if (LiquidID != "Empty")
            {
                Instance.AddComponent<BloodEye_Syringe>().L_ID = LiquidID;
                Instance.GetComponent<BloodEye_Syringe>().Finite = Finite;
                Instance.GetOrAddComponent<BloodEye_Tag>().HaveLiquidForIcon = true;
            }
            else
            {
                EmptySyringe ES = Instance.AddComponent<EmptySyringe>();
                ES.CanToggleInfinite = false;
                ES.Finite = true;
            }
            Instance.GetComponent<BoxCollider2D>().size = Instance.GetComponent<BoxCollider2D>().size - new Vector2(0, 0.075f);

        }

        public static void Register_Instance_Bottle(GameObject Instance, string LiquidID = "Empty", BloodEyeCustomLiquidPropeties BECLP = null)
        {
            if (BECLP == null)
            {
                BECLP = new BloodEyeCustomLiquidPropeties();
            }
            UnityEngine.Object.Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
            UnityEngine.Object.Destroy(Instance.GetComponent<VaseBehaviour>());
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/botlana_outline.png");
            Instance.AddComponent<CreateOutline_BloodEye>().AfterOutlineTexture = ModAPI.LoadSprite("sprites/" + BECLP.BottleTexture + ".png");
            BloodEye.Replace_PointLiquidTransferBehaviour(Instance.GetComponent<PointLiquidTransferBehaviour>());
            var phys = Instance.GetComponent<PhysicalBehaviour>();
            var prop = BECLP.BottleMaterial;
            phys.Properties = prop;
            BloodEye.AddLiquidContainerLeakingBehaviour(Instance, PointLiquidTransferBehaviourSaved);
            Bounds LiquidContainerSize = new Bounds();
            LiquidContainerSize.extents = new Vector3(BECLP.BottleBorders.x, BECLP.BottleBorders.y, 0);
            Instance.transform.Find("liquid").GetComponent<LiquidContainerController>().Container = LiquidContainerSize;
            Instance.transform.Find("liquid").localPosition = BECLP.LocalPositionLiquidBottle;
            if (LiquidID == "Empty")
            {
                Instance.GetComponent<FlaskBehaviour>().NewlySpawned = false;
            }
            else
            {
                Instance.GetComponent<FlaskBehaviour>().StartLiquid.LiquidID = LiquidID;
                Instance.GetComponent<FlaskBehaviour>().Capacity = 2.8f;
                Instance.GetComponent<FlaskBehaviour>().StartLiquid.Amount = 0f;
                Instance.GetComponent<BloodContainer>().AddLiquid(Liquid.GetLiquid(LiquidID), 2);
                Instance.GetOrAddComponent<BloodEye_Tag>().HaveLiquidForIcon = true;

            }


        }

        public static void ModAPIRegister_AlredyLiquid(string LiquidID, string Author, string ExtraID = "", bool SyringeFinity = true, BloodEyeCustomLiquidPropeties BECLP = null, string CustomIconPacket = "blood_packet", string CustomIconSyringe = "drugs_real", string CustomIconBottle = "drink_beer")
        {
            Create_Liquid_Package_And_Syringe(LiquidID, Liquid.GetLiquid(LiquidID), Author, ExtraID, SyringeFinity, BECLP, CustomIconPacket, CustomIconSyringe, CustomIconBottle);
        }

        public static void ModAPIRegister_AddNewLiquid(string LiquidID, Liquid LiquidScript, string Author, string ExtraID = "", bool SyringeFinity = true, BloodEyeCustomLiquidPropeties BECLP = null, string CustomIconPacket = "blood_packet", string CustomIconSyringe = "drugs_real", string CustomIconBottle = "drink_beer")
        {
            Liquid.Register(LiquidID, LiquidScript);
            ModAPIRegister_AlredyLiquid(LiquidID, Author, ExtraID, SyringeFinity, BECLP, CustomIconPacket, CustomIconSyringe, CustomIconBottle);
        }

        public static void Create_Liquid_Package_And_Syringe(string LiquidID, Liquid LiquidNew, string Author, string ExtraID = "", bool SyringeFinity = true, BloodEyeCustomLiquidPropeties BECLP = null, string CustomIconPacket = "blood_packet", string CustomIconSyringe = "drugs_real", string CustomIconBottle = "drink_beer")
        {

            ModAPIRegister(
                 "Package with " + LiquidNew.GetDisplayName(),
                 "Idea by " + Author + "</color>",
                  "8_" + ExtraID + LiquidID,
                  "Blood Flask",
                  "Old Blood Eye",
                  CustomIconPacket,
                  (Instance) =>
            {
                Register_Instance_Jar(Instance, LiquidID, BECLP);
            });

            ModAPIRegister(
                "Syringe with " + LiquidNew.GetDisplayName(),
                "Idea by " + Author + "</color>",
                "8_" + ExtraID + LiquidID + "_s",
                "Empty Syringe",
                "Old Blood Eye",
                CustomIconSyringe,
                (Instance) =>
            {
                Register_Instance_Syringe(Instance, LiquidID, SyringeFinity, BECLP);
            });

            ModAPIRegister(
                "Bottle with " + LiquidNew.GetDisplayName(),
                "Idea by " + Author + "</color>",
                "8_" + ExtraID + LiquidID + "_b",
                "Bottle",
                "Old Blood Eye",
                CustomIconBottle,
                (Instance) =>
            {
                Register_Instance_Bottle(Instance, LiquidID, BECLP);
            });
        }

        public static string GetModItemNameResult(string ItemName)
        {
            return "<color=#FFFFFF>" + ItemName + ModPrefix;
        }

        #region Mod Values
        private static Material GlowingMetal;
        public static LiquidContainerLeakingBehaviour PointLiquidTransferBehaviourSaved;
        public static DecalDescriptor BloodDecal;
        public static GameObject BalloonPoppedEffect;
        #endregion

        public static void CreateConsole()
        {

        }

        public static Type ConvertStringToType(string str)
        {
            Type typ = Type.GetType(str);
            return typ;
        }

        public static void CopyPropertiesTo(this object fromObject, object toObject)
        {
            PropertyInfo[] toObjectProperties = toObject.GetType().GetProperties();
            foreach (PropertyInfo propTo in toObjectProperties)
            {
                PropertyInfo propFrom = fromObject.GetType().GetProperty(propTo.Name);
                if (propFrom != null && propFrom.CanWrite)
                    propTo.SetValue(toObject, propFrom.GetValue(fromObject, null), null);
            }
        }

        public static object MakeNewPostProcessingGetSettings(object PostProcessing, string name, bool ExportPPES = false)
        {
            Debug.Log(PostProcessing);
            Debug.Log(PostProcessing.GetType());

            var l = BloodEye.GetValue("settings", PostProcessing.GetType());
            foreach (Component PPES in (IList)l)
            {
                Debug.Log(PPES.ToString());
                if (PPES.ToString() == (name + "(Clone) (UnityEngine.Rendering.PostProcessing." + name + ")"))
                {
                    Debug.Log("govno");
                    if (ExportPPES)
                    {
                        Debug.Log("mocha");
                        //PPES.
                        //Debug.Log(PPES.GetType().BaseType.);
                        return PPES.GetComponent(ConvertStringToType("UnityEngine.Rendering.PostProcessing.PostProcessSettings"));//PPES.GetType().BaseType;
                    }
                    else
                    {
                        return PPES;
                    }
                }
            }
            Debug.LogError("variable not found");
            return null;
        }

        public static void ShowAllValuesInComponentDebugLog(object Com)
        {
            if (Com != null)
            {
                Debug.Log(Com);
                Debug.Log(Com.GetType().GetFields().Length);
                foreach (FieldInfo fi in Com.GetType().GetFields())
                {
                    System.Object obj = (System.Object)Com;
                    Debug.Log("SAVICDL: Object[" + Com + "] Value[" + fi.Name + "] = " + fi.GetValue(obj).ToString());
                }
            }
            else
            {
                Debug.LogError("SAVICDL: 'Com' is null!");
            }
        }

        public static void MakeNewPostProcessing()
        {
            GameObject post = Camera.main.transform.Find("post").gameObject;
            var scripts = post.GetComponents<MonoBehaviour>();
            foreach (var script in scripts)
            {
                if (script.ToString() == "post (UnityEngine.Rendering.PostProcessing.PostProcessVolume)")
                {
                    var ppv_script = script;
                    var PPV = BloodEye.GetValue("m_InternalProfile", ppv_script);
                    Debug.Log("1");
                    var Settings = BloodEye.GetValue("settings", PPV);
                    Debug.Log("2");
                    foreach (object setting in (IList)Settings)
                    {
                        Debug.Log(setting);
                        var setting_base = setting.GetType().BaseType;
                        Debug.Log(setting_base);
                    }


                    /*Debug.Log(-1);
                    var AE = MakeNewPostProcessingGetSettings(PPV, "AutoExposure");
                    Debug.Log(0);
                    var AE2 = MakeNewPostProcessingGetSettings(PPV, "AutoExposure", true);
                    Debug.LogError(1);
                    ShowAllValuesInComponentDebugLog(AE);
                    Debug.LogError("------------------");
                    ShowAllValuesInComponentDebugLog(AE2);
                    Debug.LogError(2);*/
                    /*Debug.Log(1);
                    var PPV = BloodEye.GetValue("m_InternalProfile", ppv_script);
                    Debug.Log(2);
                    Debug.Log(3.5f);
                    var AE = MakeNewPostProcessingGetSettings(PPV, "AutoExposure");
                    Debug.Log("MAMA!!!!!!!!!!! " + AE.GetType());
                    Debug.Log(3);
                    var test = BloodEye.GetValue("eyeAdaptation", AE);
                    ShowAllValuesInComponentDebugLog(AE);

                    ShowAllValuesInComponentDebugLog(MakeNewPostProcessingGetSettings(PPV, "AutoExposure", true));*/
                    /*Debug.Log("aaaaaaaa");
                    ShowAllValuesInComponentDebugLog(test);
                    Debug.Log("NEXT");
                    BloodEye.SetValue("active", true, AE);
                    Debug.Log("papa");
                    BloodEye.SetValue("overrideState", true, test);
                    Debug.Log(4);
                    var CA = MakeNewPostProcessingGetSettings(PPV, "ChromaticAberration");
                    ShowAllValuesInComponentDebugLog(CA);
                    Debug.Log(5);
                    BloodEye.SetValue("active", true, CA);
                    Debug.Log(6);
                    BloodEye.SetValue("value", 0.1f, BloodEye.GetValue("intensity", CA));
                    BloodEye.SetValue("overrideState", true, BloodEye.GetValue("intensity", CA));
                    Debug.Log(7);
                    var B = MakeNewPostProcessingGetSettings(PPV, "Bloom");
                    ShowAllValuesInComponentDebugLog(B);
                    BloodEye.SetValue("value", 1, BloodEye.GetValue("dirtIntensity", B));
                    BloodEye.SetValue("overrideState", true, BloodEye.GetValue("dirtIntensity", B));
                    Debug.Log(8);
                    BloodEye.SetValue("value", ModAPI.LoadTexture("sprites/funny/bloom.png"), BloodEye.GetValue("dirtTexture", B));
                    BloodEye.SetValue("overrideState", true, BloodEye.GetValue("dirtTexture", B));
                    Debug.Log(9);
                    BloodEye.SetValue("value", 100, BloodEye.GetValue("diffusion", B));
                    BloodEye.SetValue("overrideState", true, BloodEye.GetValue("diffusion", B));
                    Debug.Log(10);*/
                }
            }

            //var PPVScript = Camera.main.transform.Find("post").GetComponent(GetScriptFromDLL("Unity.Postprocessing.Runtime","UnityEngine.Rendering.PostProcessing"));
            //var PPV = BloodEye.GetValue("profile",PPVScript);
            //Debug.Log("TYTA!!!!!!!!! "+PPVScript.ToString()+" + "+PPV.ToString());
            /*AutoExposure AE = PostProcessProfile_BloodEye.GetSetting<AutoExposure>();
            AE.eyeAdaptation.value = EyeAdaptation.Fixed;
            AE.eyeAdaptation.overrideState = true;
            ChromaticAberration CA = PostProcessProfile_BloodEye.GetSetting<ChromaticAberration>();
            CA.active = true;
            CA.intensity.value = 0.1f;
            CA.intensity.overrideState = true;
            Bloom B = PostProcessProfile_BloodEye.GetSetting<Bloom>();
            B.dirtIntensity.value = 1;
            B.dirtIntensity.overrideState = true;
            B.dirtTexture.value = ModAPI.LoadTexture("sprites/funny/bloom.png");
            B.dirtTexture.overrideState = true;
            B.diffusion.value = 100;
            B.diffusion.overrideState = true;*/

        }

        public static void StartMod_Later()
        {
            GameObject UI = GameObject.Find("Canvas");
            UI.transform.Find("Catalog").GetComponent<CatalogBehaviour>().SetCategory(ModAPI.FindCategory("Old Blood Eye"));
        }

        public static void StartMod()
        {
            GameObject GlobalObj = GameObject.Find("Global");
            GameObject BloodEyeGlobal_Object = new GameObject("BloodEyeGlobal");
            GameObject BloodEyeStartLater = new GameObject("BloodEye_Later");
            BloodEyeStartLater.transform.SetParent(BloodEyeGlobal_Object.transform);
            BloodEyeStartLater.AddComponent<ModStartLater>();
            BloodEyeGlobal_Object.AddComponent<BloodEyeGlobal>();
            BloodEyeGlobal_Object.transform.SetParent(GlobalObj.transform);
            GameObject MetalMaterialPrefab = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
            GlowingMetal = UnityEngine.Object.Instantiate(MetalMaterialPrefab.GetComponent<SpriteRenderer>().sharedMaterial);
            GlowingMetal.name = "GlowingMetal";
            UnityEngine.Object.Destroy(MetalMaterialPrefab);

            SpriteRenderer SR = GameObject.Find("Thumbnail Creator/Background").GetComponent<SpriteRenderer>();
            SR.sprite = ModAPI.LoadSprite("sprites/thum.png", 256f / 35f); ;

            GameObject FlowLiquid = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Liquid Canister").Prefab);
            PointLiquidTransferBehaviourSaved = UnityEngine.Object.Instantiate(FlowLiquid.GetComponent<LiquidContainerLeakingBehaviour>());
            PointLiquidTransferBehaviourSaved.gameObject.transform.position = new Vector3(-10000, -10000, 0);
            UnityEngine.Object.Destroy(FlowLiquid);

            GameObject Person = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Human").Prefab);
            GameObject Limb = Person.transform.Find("Head").gameObject;

            BloodDecal = UnityEngine.Object.Instantiate(Limb.GetComponent<LimbBehaviour>().BloodDecal);

            UnityEngine.Object.Destroy(Person);
            CreateConsole();
            NotificationControllerBehaviour NCB = GameObject.Find("NotificationArea").GetComponent<NotificationControllerBehaviour>();
            NCB.MaximumAllowedNotifications = 34U;
            NCB.NotificationLifetime = 20;
            //NCB.NotificationPrefab.transform.Find("TextMeshPro Text").GetComponent<TextMeshProUGUI>().overrideColorTags = true;
            NCB.NotificationPrefab.GetOrAddComponent<BloodEye_Notification>().NCB = NCB;

            GameObject Balloon = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Balloon").Prefab);
            BalloonPoppedEffect = UnityEngine.Object.Instantiate(Balloon.GetComponent<BalloonBehaviour>().PoppedEffect);
            UnityEngine.Object.Destroy(Balloon);

            GameObject UI = GameObject.Find("Canvas");
            TextMeshProUGUI StatusBarFollowingText = UI.transform.Find("Status bar").Find("Follow Status").Find("TextMeshPro Text").GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI Tooltip = UI.transform.Find("Catalog").GetComponent<CatalogBehaviour>().TooltipText;
            Tooltip.fontSizeMax = 26;
            Tooltip.fontSizeMin = 0;
            Tooltip.horizontalAlignment = TMPro.HorizontalAlignmentOptions.Center;
            Tooltip.verticalAlignment = TMPro.VerticalAlignmentOptions.Middle;
            ScrollRect ItemPanel = UI.transform.Find("Catalog").Find("ItemPanel").GetComponent<ScrollRect>();
            //ItemPanel.movementType = ScrollRect.MovementType.Elastic;
            UI.transform.Find("Catalog").Find("resize handle").GetComponent<ResizableUIElementHandle>().Step = 1;
            UI.transform.Find("SelectionBox").GetComponent<Image>().color = new Color(1, 0, 0, 0.266f);

            MakeNewPostProcessing();
        }

        [Obsolete]

        public static void OnLoad_Start()
        {
            GameObject UI = GameObject.Find("Canvas");
            UI.transform.Find("Main").Find("Logo(Text)").gameObject.SetActive(false);
            UI.transform.Find("Main").Find("Logo").gameObject.SetActive(true);
            UI.transform.Find("Main").Find("Logo").gameObject.GetComponent<Image>().sprite = ModAPI.LoadSprite("sprites/funny/logo.png", 1f, false);
            UI.transform.Find("Main").Find("Logo").transform.localScale = new Vector3(2, 2, 1);
        }

        [Obsolete]
        public static void Main()
        {
            StartMod();
            CategoryCreator_BloodEye.Create(ModAPI.LoadSprite("sprites/icon/icon.png"), "Old Blood Eye", "", false);
            //CategoryCreator_BloodEye.Create(ModAPI.LoadSprite("sprites/icon/icon_new.png"), "Blood Raw 5", "", true);

            /*
             0_* = new
             0 = peoples and etc
             1 = fireguns
             2.5 = explosive
             2 = meles
             3 = small items
             4 = items
             5 = interactive items
             //6 = explosive// OLD
             7 = etc
             8 = liquid
             */

            ModAPIRegister(
                "Empty Package",
                "",
                "8_000_Base_Empty",
                "Flask",
                "Old Blood Eye",
                "empty_packet",
                (Instance) =>
            {
                Register_Instance_Jar(Instance);
            });
            ModAPIRegister(
                 "Empty Syringe",
                 "",
                 "8_000_Base_Empty_s",
                 "Empty Syringe",
                 "Old Blood Eye",
                 "empty_syringe",
                 (Instance) =>
             {
                 Register_Instance_Syringe(Instance);
             });

            ModAPIRegister(
                "Empty Bottle",
                "",
                "8_000_Base_Empty_b",
                "Bottle",
                "Old Blood Eye",
                "empty_bottle",
                (Instance) =>
            {
                Register_Instance_Bottle(Instance);
            });
            ModAPIRegister_AddNewLiquid("BLRAW_WATER", new BloodEye_L_Water(), "<color=green>Woowz11", "AAA_Base_");
            ModAPIRegister_AddNewLiquid("BLRAW_NITROGEN_LIQUID", new BloodEye_L_Nitrogen(), "<color=green>Woowz11", "", false);
            ModAPIRegister_AddNewLiquid("BLRAW_SALINE", new BloodEye_L_Saline(), "<color=red>PavkaLakar");
            ModAPIRegister_AlredyLiquid("BLOOD", "<color=white>Original Game", "AAA_Base_z_");
            ModAPIRegister_AlredyLiquid("OIL", "<color=white>Original Game", "zzz_orig_game_");
            ModAPIRegister_AlredyLiquid("NITRO", "<color=white>Original Game", "zzz_orig_game_");
            ModAPIRegister_AlredyLiquid("ADRENALINE", "<color=white>Original Game", "zzz_orig_game_");
            ModAPIRegister_AlredyLiquid("TRITIUM", "<color=white>Original Game", "zzz_orig_game_", true, null, "rad", "drugs_real", "rad2");
            ModAPIRegister_AlredyLiquid("EXOTIC LIQUID", "<color=white>Original Game", "zzz_orig_game_");
            ModAPIRegister_AddNewLiquid("BLRAW_ZOMBIE_LIQUID", new BloodEye_L_Zombie(), "<color=green>Woowz11", "", false);
            ModAPIRegister_AddNewLiquid("BLRAW_HEROIN", new BloodEye_Heroine(), "<color=green>Woowz11", "drug");
            ModAPIRegister_AddNewLiquid("BLRAW_METHAMPHETAMINE", new BloodEye_METHAMPHETAMINE(), "<color=green>Woowz11", "drug");
            ModAPIRegister_AddNewLiquid("BLRAW_DESOMORPHINE", new BloodEye_DESOMORPHINE(), "<color=green>Woowz11", "drug");
            ModAPIRegister_AddNewLiquid("BLRAW_METHCATHINONE", new BloodEye_METHCATHINONE(), "<color=green>Woowz11", "drug");
            ModAPIRegister_AddNewLiquid("BLRAW_WASTE_LIQUID", new BloodEye_WASTE_LIQUID(), "<color=green>Woowz11", "");
            ModAPIRegister_AddNewLiquid("BLRAW_CANCER_LUNGS", new BloodEye_Cancer_Lungs(), "<color=green>Woowz11", "cancer");
            ModAPIRegister_AddNewLiquid("BLRAW_CANCER_HEART", new BloodEye_Cancer_Heart(), "<color=green>Woowz11", "cancer");
            ModAPIRegister_AddNewLiquid("BLRAW_CANCER_SKIN", new BloodEye_Cancer_Skin(), "<color=green>Woowz11", "cancer");
            ModAPIRegister_AddNewLiquid("BLRAW_CANCER_BONES", new BloodEye_Cancer_Bones(), "<color=green>Woowz11", "cancer");
            ModAPIRegister_AddNewLiquid("BLRAW_CANCER_BRAIN", new BloodEye_Cancer_Brain(), "<color=green>Woowz11", "cancer");
            ModAPIRegister_AddNewLiquid("BLRAW_CANCER_BLOOD", new BloodEye_Cancer_Blood(), "<color=green>Woowz11", "cancer");
            ModAPIRegister_AddNewLiquid("BLRAW_ALCHOGOL", new BloodEye_Alchogol(), "<color=green>Woowz11", "alchogol", false, new BloodEyeCustomLiquidPropeties() { BottleMaterial = ModAPI.FindPhysicalProperties("Glass") });
            ModAPIRegister_AddNewLiquid("BLRAW_VODKA", new BloodEye_Vodka(), "<color=green>Woowz11", "alchogol", false, new BloodEyeCustomLiquidPropeties() { BottleTexture = "vodka", BottleMaterial = ModAPI.FindPhysicalProperties("Glass") });
            ModAPIRegister_AddNewLiquid("BLRAW_BEER", new BloodEye_Beer(), "<color=green>Woowz11", "alchogol", false, new BloodEyeCustomLiquidPropeties() { BottleTexture = "beer", LocalPositionLiquidBottle = new Vector2(0, -0.07f), BottleBorders = new Vector2(0.17f, 0.45f), BottleMaterial = ModAPI.FindPhysicalProperties("Glass") });
            ModAPIRegister_AddNewLiquid("BLRAW_WHISKEY", new BloodEye_Whiskey(), "<color=green>Woowz11", "alchogol", false, new BloodEyeCustomLiquidPropeties() { BottleMaterial = ModAPI.FindPhysicalProperties("Glass") });
            ModAPIRegister_AddNewLiquid("BLRAW_ABSINTHE", new BloodEye_Absinthe(), "<color=green>Woowz11", "alchogol", false, new BloodEyeCustomLiquidPropeties() { BottleMaterial = ModAPI.FindPhysicalProperties("Glass") });
            ModAPIRegister_AddNewLiquid("BLRAW_COGNAC", new BloodEye_Cognac(), "<color=green>Woowz11", "alchogol", false, new BloodEyeCustomLiquidPropeties() { BottleMaterial = ModAPI.FindPhysicalProperties("Glass") });
            ModAPIRegister_AddNewLiquid("BLRAW_CHAMPAGNE", new BloodEye_Champagne(), "<color=green>Woowz11", "alchogol", false, new BloodEyeCustomLiquidPropeties() { BottleMaterial = ModAPI.FindPhysicalProperties("Glass") });
            ModAPIRegister_AddNewLiquid("BLRAW_WINE", new BloodEye_Wine(), "<color=green>Woowz11", "alchogol", false, new BloodEyeCustomLiquidPropeties() { BottleMaterial = ModAPI.FindPhysicalProperties("Glass") });
            ModAPIRegister_AddNewLiquid("BLRAW_SAMOGON", new BloodEye_Samogon(), "<color=green>Woowz11", "alchogol", false, new BloodEyeCustomLiquidPropeties() { BottleMaterial = ModAPI.FindPhysicalProperties("Glass") });
            ModAPIRegister_AddNewLiquid("BLRAW_MORPHINE", new BloodEye_Morphine(), "<color=red>PavkaLakar", "");
            ModAPIRegister_AddNewLiquid("BLRAW_GASOLINE", new BloodEye_Gasoline(), "<color=green>Woowz11", "");
            //ModAPIRegister_AlredyLiquid("GASOLINE", "<color=white>Original Game", "zzz_orig_game_");

            CreateNewLiquidMix("REANIMATION AGENT", "TRITIUM", "BLRAW_ZOMBIE_LIQUID", 0.25f);
            CreateNewLiquidMix("REANIMATION AGENT", "BLRAW_HEROIN", "BLRAW_ZOMBIE_LIQUID", 1f);
            CreateNewLiquidMix("NITRO", "EXOTIC LIQUID", "BLRAW_HEROIN");
            CreateNewLiquidMix("NITRO", "EXOTIC LIQUID", "BLRAW_METHAMPHETAMINE");
            CreateNewLiquidMix("NITRO", "EXOTIC LIQUID", "BLRAW_DESOMORPHINE");
            CreateNewLiquidMix("NITRO", "EXOTIC LIQUID", "BLRAW_METHCATHINONE");
            CreateNewLiquidMix("OIL", "BLRAW_SALINE", "BLOOD", 1f);
            CreateNewLiquidMix("BLOOD", "BLRAW_CANCER_BLOOD", "BLRAW_CANCER_BLOOD", 0.001f);
            CreateNewLiquidMix("BLRAW_WASTE_LIQUID", "EXOTIC LIQUID", "TRITIUM", 1f);
            CreateNewLiquidMix("BLRAW_WASTE_LIQUID", "EXOTIC LIQUID", "BLRAW_WATER", 1f);
            CreateNewLiquidMix("BLRAW_WASTE_LIQUID", "EXOTIC LIQUID", "OIL", 1f);
            CreateNewLiquidMix("OIL", "TRITIUM", "BLRAW_WATER", "BLRAW_WASTE_LIQUID", 0.01f);
            CreateNewLiquidMix("BLRAW_SALINE", "TRITIUM", "GORSE BLOOD", 1f);
            CreateNewLiquidMix("GORSE BLOOD", "BLRAW_WATER", "ACID", 0.01f);
            CreateNewLiquidMix("BLOOD", "BLRAW_CANCER_HEART", "BLRAW_CANCER_LUNGS", 0.005f);
            CreateNewLiquidMix("BLOOD", "BLRAW_CANCER_HEART", "BLRAW_CANCER_BONES", 0.005f);
            CreateNewLiquidMix("BLOOD", "BLRAW_CANCER_HEART", "BLRAW_CANCER_BRAIN", 0.005f);
            CreateNewLiquidMix("BLOOD", "BLRAW_CANCER_HEART", "BLRAW_CANCER_BLOOD", 0.005f);
            CreateNewLiquidMix("BLOOD", "BLRAW_CANCER_HEART", "BLRAW_CANCER_SKIN", 0.005f);
            CreateNewLiquidMix("BLOOD", "TRITIUM", "BLRAW_CANCER_HEART", 0.1f);
            CreateNewLiquidMix("BLOOD", "TRITIUM", "BLRAW_CANCER_BLOOD", 0.1f);
            CreateNewLiquidMix("BLOOD", "TRITIUM", "BLRAW_CANCER_SKIN", 0.1f);
            CreateNewLiquidMix("BLOOD", "TRITIUM", "BLRAW_CANCER_LUNGS", 0.1f);
            CreateNewLiquidMix("BLOOD", "TRITIUM", "BLRAW_CANCER_BONES", 0.1f);
            CreateNewLiquidMix("BLOOD", "TRITIUM", "BLRAW_CANCER_BRAIN", 0.1f);
            CreateNewLiquidMix("BLOOD", "BLRAW_WASTE_LIQUID", "BLRAW_CANCER_HEART", 0.05f);
            CreateNewLiquidMix("BLOOD", "BLRAW_WASTE_LIQUID", "BLRAW_CANCER_BLOOD", 0.05f);
            CreateNewLiquidMix("BLOOD", "BLRAW_WASTE_LIQUID", "BLRAW_CANCER_SKIN", 0.05f);
            CreateNewLiquidMix("BLOOD", "BLRAW_WASTE_LIQUID", "BLRAW_CANCER_LUNGS", 0.05f);
            CreateNewLiquidMix("BLOOD", "BLRAW_WASTE_LIQUID", "BLRAW_CANCER_BONES", 0.05f);
            CreateNewLiquidMix("BLOOD", "BLRAW_WASTE_LIQUID", "BLRAW_CANCER_BRAIN", 0.05f);
            CreateNewLiquidMix("BLRAW_CANCER_HEART", "BLRAW_ZOMBIE_LIQUID", "BLRAW_ZOMBIE_LIQUID", 1f);
            CreateNewLiquidMix("BLRAW_CANCER_BLOOD", "BLRAW_ZOMBIE_LIQUID", "BLRAW_ZOMBIE_LIQUID", 1f);
            CreateNewLiquidMix("BLRAW_CANCER_SKIN", "BLRAW_ZOMBIE_LIQUID", "BLRAW_ZOMBIE_LIQUID", 1f);
            CreateNewLiquidMix("BLRAW_CANCER_LUNGS", "BLRAW_ZOMBIE_LIQUID", "BLRAW_ZOMBIE_LIQUID", 1f);
            CreateNewLiquidMix("BLRAW_CANCER_BONES", "BLRAW_ZOMBIE_LIQUID", "BLRAW_ZOMBIE_LIQUID", 1f);
            CreateNewLiquidMix("BLRAW_CANCER_BRAIN", "BLRAW_ZOMBIE_LIQUID", "BLRAW_ZOMBIE_LIQUID", 1f);
            CreateNewLiquidMix("BLRAW_BEER", "ADRENALINE", "BEVERAGE M04", 0.1f);
            CreateNewLiquidMix("BEVERAGE M04", "OIL", "BLRAW_BEER", 0.1f);
            CreateNewLiquidMix("BLRAW_WATER", "BLRAW_ALCHOGOL", "BLRAW_VODKA", 1f);
            CreateNewLiquidMix("BLRAW_MORPHINE", "BLRAW_ZOMBIE_LIQUID", "BLOOD", 1f);
            CreateNewLiquidMix("BLRAW_GASOLINE", "BLRAW_ALCHOGOL", "BLRAW_BEER");
            CreateNewLiquidMix("OIL", "BLRAW_VODKA", "BLRAW_COGNAC");
            CreateNewLiquidMix("TRITIUM", "BLRAW_ALCHOGOL", "BLRAW_ABSINTHE");
            CreateNewLiquidMix("OIL", "BLRAW_ALCHOGOL", "BLRAW_GASOLINE");


            ModAPIRegister(
                "Metal barrel",
                "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Old Blood Eye 4]",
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
                BloodEye.AddLiquidContainerLeakingBehaviour(Instance, PointLiquidTransferBehaviourSaved);

                Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                {
                        ModAPI.LoadSprite("sprites/metalicbarel.png"),
                        ModAPI.LoadSprite("sprites/metalbarrel.png"),

                };
                if (UnityEngine.Random.Range(0, 100) > 50)
                {
                    if (UnityEngine.Random.Range(0, 100) > 50)
                    {
                        Instance.GetComponent<BloodContainer>().AddLiquid(Liquid.GetLiquid("BLRAW_GASOLINE"), 50);
                    }
                    else
                    {
                        Instance.GetComponent<BloodContainer>().AddLiquid(Liquid.GetLiquid("OIL"), 50);
                    }

                }

            });

            ModAPIRegister(
                "Atom Bomb",
                "From <color=yellow>[Old Blood Eye 1]",
                "2.5_zatombomb",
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
                "Drawn by <color=green>Woowz11 <color=yellow>[Old Blood Eye 1]",
                "2.5_zatombomb_yellow",
                "Atom Bomb",
                "Old Blood Eye",
                "sus",
                (Instance) =>
            {

                UnityEngine.Object.Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
                BloodEye.Make_new_collider(Instance, ModAPI.LoadSprite("sprites/yellowawfulbob.png"), ModAPI.LoadSprite("sprites/yellowawfulbob_col.png", 10f));
                UnityEngine.Object.Destroy(Instance.GetComponent<FlaskBehaviour>());

            });

            ModAPIRegister(
                "Pipes Atom Bomb",
                "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 1]",
                "2.5_zatombomb_pipes",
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
                FlaskBehaviour Container = Instance.GetOrAddComponent<FlaskBehaviour>();
                Container.Capacity = 100;
                Instance.GetComponent<FlaskBehaviour>().StartLiquid.LiquidID = "TRITIUM";
                Instance.GetComponent<FlaskBehaviour>().StartLiquid.Amount = 1f;
                Instance.GetComponent<BloodContainer>().AddLiquid(Liquid.GetLiquid("TRITIUM"), 200);
                BloodEye.AddLiquidContainerLeakingBehaviour(Instance, PointLiquidTransferBehaviourSaved);
                Instance.GetComponent<DamagableMachineryBehaviour>().FirearmDamageMultiplier = 10000000000;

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
                "Sword",
                "Drawn by <color=green>Woowz11",
                "2_sword",
                "Sword",
                "Old Blood Eye",
                "echkalibur",
                (Instance) =>
            {
                Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/nikto_ne_ysnet.png");
                Instance.AddComponent<CreateOutline_BloodEye>().AfterOutlineTexture = ModAPI.LoadSprite("sprites/newswordold.png", 2);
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

                Instance.GetOrAddComponent<MultipleSpriteHumanBehaviour>().person = person;
                Instance.GetComponent<MultipleSpriteHumanBehaviour>().Textures = new Texture2D[]
                {
                            ModAPI.LoadTexture("sprites/mujik.png"),
                            ModAPI.LoadTexture("sprites/pSkin.png"),
                };
                Instance.GetComponent<MultipleSpriteHumanBehaviour>().Textures_m = new Texture2D[]
    {
                            ModAPI.LoadTexture("sprites/FleshBody.png"),
                            ModAPI.LoadTexture("sprites/peopleMEAT.png"),
    };
                Instance.GetComponent<MultipleSpriteHumanBehaviour>().Textures_s = new Texture2D[]
    {
                            ModAPI.LoadTexture("sprites/Skeleton.png"),
                            ModAPI.LoadTexture("sprites/peopleSKELETON.png"),
    };
                BloodEye.SetHumanNewNeck(Instance);
                BloodEye.MakeNewBonesAngles(Instance);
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

                Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/fe_outline.png");
                Instance.GetOrAddComponent<RandomSpriteBehaviour>().RefreshOutlineOnChange = false;
                Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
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
               BloodEye.AddLiquidContainerLeakingBehaviour(Instance, PointLiquidTransferBehaviourSaved);
               if (UnityEngine.Random.Range(0, 100) > 50)
               {
                   Instance.GetComponent<BloodContainer>().AddLiquid(Liquid.GetLiquid("BLRAW_WATER"), 50);
               }

           });

            ModAPIRegister(
                "M249",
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
                FirearmBehaviour fab = Instance.GetOrAddComponent<FirearmBehaviour>();
                fab.FireDelay = 0.05f;
                fab.Cartridge = ModAPI.FindCartridge("5.56x45mm");
                fab.AutomaticFireInterval = 0.08f;
                Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);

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
                ModAPI.KeepExtraObjects();
                var Slide = Instance.transform.Find("Slide");
                Slide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/gleck_s.png");
                Slide.localPosition = new Vector3(0, 0.0855f, 0);
                BloodEye.SetValue("startPos", new Vector3(0, 0.0855f, 0), Slide.GetComponent<TranslationAnimationBehaviour>());
                Slide.GetComponent<TranslationAnimationBehaviour>().Multiplier = -0.07f;

                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/gleck_out.png");
                Instance.AddComponent<CreateOutline_BloodEye>().AfterOutlineTexture = ModAPI.LoadSprite("sprites/gleck.png");
                Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
                FirearmBehaviour fab = Instance.GetOrAddComponent<FirearmBehaviour>();
                fab.FireDelay = 0.05f;
                Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);
                fab.Automatic = true;
                fab.AutomaticFireInterval = 1;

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
                ModAPI.KeepExtraObjects();
                var Slide = Instance.transform.Find("Slide");
                Slide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/glop_s.png");
                Slide.localPosition = new Vector3(0, 0.0855f, 0);
                BloodEye.SetValue("startPos", new Vector3(0, 0.0855f, 0), Slide.GetComponent<TranslationAnimationBehaviour>());
                Slide.GetComponent<TranslationAnimationBehaviour>().Multiplier = -0.07f;
                Slide.GetComponent<TranslationAnimationBehaviour>().Duration = 0.05f;

                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/glop_out.png");
                Instance.AddComponent<CreateOutline_BloodEye>().AfterOutlineTexture = ModAPI.LoadSprite("sprites/glop.png");
                Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
                FirearmBehaviour fab = Instance.GetOrAddComponent<FirearmBehaviour>();
                fab.FireDelay = 0.05f;
                Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);
                fab.Automatic = true;
                fab.AutomaticFireInterval = 0.2f;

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
                 "Sledgehammer",
                 "From <color=yellow>[Blood Eye 4]",
                 "2_Sledgehammer",
                 "Hammer",
                 "Old Blood Eye",
                 "osy",
                 (Instance) =>
             {

                 BloodEye.Make_new_collider(Instance, ModAPI.LoadSprite("sprites/molot.png"), ModAPI.LoadSprite("sprites/molotcol.png", 10f));
                 var phys = Instance.GetOrAddComponent<PhysicalBehaviour>();
                 var prop = ModAPI.FindPhysicalProperties("Metal");
                 prop.Conducting = false;
                 prop.Flammability = 0f;
                 prop.Burnrate = 0f;
                 phys.Properties = prop;
                 Instance.AddComponent<MakeArmHingeRotation>();
                 Instance.GetComponent<Rigidbody2D>().centerOfMass = new Vector2(0, 0.42f);
                 Instance.GetComponent<PhysicalBehaviour>().InitialMass = 1.1f;
                 Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1.1f;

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
                BloodEye.MakeNewBonesAngles(Instance);
            });

            ModAPIRegister(
                "Walter White",
                "Drawn by <color=green>Woowz11\n</color>From <color=purple>[Breaking Bad]",
                "0_zzz_extrahumans_breakingbad_walter",
                "Human",
                "Old Blood Eye",
                "drug_maker",
                (Instance) =>
            {

                var skin = ModAPI.LoadTexture("sprites/wolter_put_your_dick_away_wolter_I_dont_want_make_you_sex_right_now.png");
                var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
                var bone = ModAPI.LoadTexture("sprites/Skala.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);
                BloodEye.SetHumanNewNeck(Instance);
                BloodEye.SetHumanHeight(Instance, 1.79f);
                for (int i = 0; i < person.Limbs.Length; i++)
                {
                    person.Limbs[i].GetComponent<BloodContainer>().RemoveLiquid(Liquid.GetLiquid("BLOOD"), 0.1f);
                    person.Limbs[i].GetComponent<BloodContainer>().AddLiquid(Liquid.GetLiquid("BLRAW_CANCER_LUNGS"), 0.1f);
                }
                BloodEye.MakeNewBonesAngles(Instance);
            });

            ModAPIRegister(
                "T-800 (Terminator)",
                "Drawn by <color=green>Woowz11\n</color>From <color=purple>[Terminator 2: Judgment Day]",
                "0_zzz_Terminator_schwarzenegger",
                "Android",
                "Old Blood Eye",
                "headexplodus",
                (Instance) =>
            {

                var skin = ModAPI.LoadTexture("sprites/terminator.png");
                var flesh = ModAPI.LoadTexture("sprites/terminator_skelet_red.png");
                var bone = ModAPI.LoadTexture("sprites/terminator_skelet.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);
                BloodEye.SetHumanNewNeck(Instance);
                BloodEye.SetHumanHeight(Instance, 1.88f);/*Real height 1.8*/
                for (int i = 0; i < person.Limbs.Length; i++)
                {
                    person.Limbs[i].SpeciesIdentity = "FakeHuman";
                    person.Limbs[i].gameObject.GetComponent<LimbBehaviour>().BloodLiquidType = "BLOOD";
                    person.Limbs[i].GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");
                    person.Limbs[i].GetComponent<SkinMaterialHandler>().ShouldGlowWhenHot = false;
                    GameObject.Destroy(person.Limbs[i].GetComponent<AndroidSparkCreator>());
                    person.Limbs[i].GetComponent<LimbBehaviour>().BloodDecal = BloodDecal;
                    person.Limbs[i].GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                    if (person.Limbs[i].GetComponent<BloodEye_Tag>() == null)
                    {
                        person.Limbs[i].GetComponent<PhysicalBehaviour>().InitialMass *= 3f;
                        person.Limbs[i].GetComponent<PhysicalBehaviour>().TrueInitialMass *= 3f;
                    }
                    //person.Limbs[i].gameObject.GetComponent<LimbBehaviour>().IsAndroid = false;
                }
                person.SetBruiseColor(103, 42, 73);
                person.SetRottenColour(231, 225, 190);
                person.SetSecondBruiseColor(144, 0, 6);
                person.SetThirdBruiseColor(199, 166, 69);
                person.SetBloodColour(159, 0, 6);
                Instance.AddComponent<AwayAdrenaline>();
                BloodEye.MakeNewBonesAngles(Instance);
            });

            ModAPIRegister(
                "Richard Rick Grimes",
                "Drawn by <color=green>Woowz11\n</color>From <color=purple>[The Walking Dead]",
                "0_zzz_extrahumans_walkingdead_rick",
                "Human",
                "Old Blood Eye",
                "zombiekiller",
                (Instance) =>
            {

                var skin = ModAPI.LoadTexture("sprites/rick.png");
                var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
                var bone = ModAPI.LoadTexture("sprites/Skala.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);
                BloodEye.SetHumanNewNeck(Instance);
                BloodEye.SetHumanHeight(Instance, 1.78f);
                BloodEye.MakeNewBonesAngles(Instance);
                Instance.AddComponent<AwayAdrenaline>();
            });

            ModAPIRegister(
                "Clown 'Art'",
                "Drawn by <color=green>Woowz11\n</color>From <color=purple>[Terrifier]",
                "0_zzz_extrahumans_terrifier_clown",
                "Human",
                "Old Blood Eye",
                "oleg",
                (Instance) =>
            {

                var skin = ModAPI.LoadTexture("sprites/clown.png");
                var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
                var bone = ModAPI.LoadTexture("sprites/Skala.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);
                BloodEye.SetHumanNewNeck(Instance);
                BloodEye.SetHumanHeight(Instance, 1.93f);
                BloodEye.MakeNewBonesAngles(Instance);
                Instance.AddComponent<AwayAdrenaline>();
            });

            ModAPIRegister(
                 "Peter Griffin",
                 "Drawn by <color=green>Woowz11\n</color>From <color=purple>[Family Guy]",
                 "0_zzz_extrahumans_family_guy_peter",
                 "Human",
                 "Old Blood Eye",
                 "sanktpeterburg",
                 (Instance) =>
             {

                 var skin = ModAPI.LoadTexture("sprites/petergriffin.png");
                 var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
                 var bone = ModAPI.LoadTexture("sprites/Skala.png");

                 var person = Instance.GetOrAddComponent<PersonBehaviour>();

                 person.SetBodyTextures(skin, flesh, bone, 1);
                 BloodEye.SetHumanNewNeck(Instance);
                 BloodEye.SetHumanHeight(Instance, 1.81f);/*Fictional height*/
                 BloodEye.MakeNewBonesAngles(Instance);
             });

            ModAPIRegister(
                 "Jesus Christ",
                 "Drawn by <color=red>PavkaLakar\n</color>From <color=purple>[Bible]",
                 "0_zzz_extrahumans_reallife_bible_jesus",
                 "Human",
                 "Old Blood Eye",
                 "cheeseus",
                 (Instance) =>
             {

                 var skin = ModAPI.LoadTexture("sprites/jesus.png");
                 var flesh = ModAPI.LoadTexture("sprites/Bread.png");
                 var bone = ModAPI.LoadTexture("sprites/Skala.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);

                for (int i = 0; i < person.Limbs.Length; i++)
                {
                    person.Limbs[i].gameObject.GetComponent<LimbBehaviour>().BloodLiquidType = "BLRAW_WINE";
                }
                BloodEye.SetHumanNewNeck(Instance);
                BloodEye.SetHumanHeight(Instance, 1.55f);
                BloodEye.MakeNewBonesAngles(Instance);
             });

            ModAPIRegister(
                 "Freddy Bear",
                 "Drawn by <color=green>Woowz11\n</color>From <color=purple>[Five Nights at Freddy]",
                 "0_zzz_extrahumans_fnaf_freddy",
                 "Android",
                 "Old Blood Eye",
                 "chitofreddyfasber",
                 (Instance) =>
             {

                 var skin = ModAPI.LoadTexture("sprites/freddy.png");
                 var flesh = ModAPI.LoadTexture("sprites/chidefreddyfazbear.png");
                 var bone = ModAPI.LoadTexture("sprites/endo.png");

                 var person = Instance.GetOrAddComponent<PersonBehaviour>();

                 person.SetBodyTextures(skin, flesh, bone, 1);
                 BloodEye.SetHumanNewNeck(Instance);
                 BloodEye.SetHumanHeight(Instance, 2.2f);/*Fictional height*/
                 BloodEye.MakeNewBonesAngles(Instance);

                 for (int i = 0; i < person.Limbs.Length; i++)
                 {
                     GameObject.Destroy(person.Limbs[i].GetComponent<AndroidSparkCreator>());
                 }
                /*
                var head = Instance.transform.Find("Head").gameObject;
                var glasses = ModAPI.CreatePhysicalObject("Glasses", ModAPI.LoadSprite("sprites/cyl.png"));
                        glasses.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Glass");
                        SpriteRenderer glassesSprite = glasses.GetComponent<SpriteRenderer>();

                        glassesSprite.sortingOrder = 2;
                        glassesSprite.sortingLayerName = "Foreground";
                        glasses.transform.SetParent(Instance.transform);
                        glasses.transform.localPosition = new Vector3(0.1003f, 0.9108f, 0f);
                        glasses.transform.localScale = new Vector3(1f, 1f, 0f);
                        var glassesCol = glasses.GetComponent<BoxCollider2D>();
                        glassesCol.offset = new Vector2(0.143f, 0.029f);
                        glassesCol.size = new Vector2(0.488f, 0.143f);
                        UnityEngine.GameObject.Destroy(glasses.GetComponent<DestroyableBehaviour>());
                        FixedJoint2D glassesJoint = glasses.AddComponent<FixedJoint2D>();
                        glassesJoint.connectedBody = head.GetComponent<Rigidbody2D>();
                        glassesJoint.anchor = new Vector2(0.1429f, 0f);
                        glassesJoint.connectedAnchor = new Vector2(0.2000f, 0f);
                        glassesJoint.dampingRatio = 0.2f;
                        glassesJoint.frequency = 15f;
                        glassesJoint.breakForce = 300;
                        glassesJoint.breakTorque = 3000000f;
                        glassesJoint.autoConfigureConnectedAnchor = false;
                        glasses.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Glass");
                        glasses.GetComponent<PhysicalBehaviour>().InitialMass = 0.0208f;
                        glasses.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.0208f;
                        glasses.GetComponent<Rigidbody2D>().mass = 0.0208f;

                        */

             });

            ModAPIRegister(
                "Jesse Pinkman",
                "Drawn by <color=green>Woowz11\n</color>From <color=purple>[Breaking Bad]",
                "0_zzz_extrahumans_breakingbad_jesse",
                "Human",
                "Old Blood Eye",
                "drug_maker_jr",
                (Instance) =>
            {

                var skin = ModAPI.LoadTexture("sprites/my_dog_name_is_jaycee.png");
                var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
                var bone = ModAPI.LoadTexture("sprites/Skala.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);
                BloodEye.SetHumanNewNeck(Instance);
                BloodEye.SetHumanHeight(Instance, 1.73f);
                BloodEye.MakeNewBonesAngles(Instance);
            });

            ModAPIRegister(
                "MORGENSHTERN",
                "Drawn by <color=red>PavkaLakar\n</color>From <color=purple>[Real Life]",
                "0_zzz_extrahumans_reallife_rap_morgen",
                "Human",
                "Old Blood Eye",
                "homo",
                (Instance) =>
            {

                var skin = ModAPI.LoadTexture("sprites/morgenpiches.png");
                var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
                var bone = ModAPI.LoadTexture("sprites/Skala.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);
                BloodEye.SetHumanNewNeck(Instance);
                BloodEye.SetHumanHeight(Instance, 1.85f);
                BloodEye.MakeNewBonesAngles(Instance);
            });

            ModAPIRegister(
                 "Gregory House",
                 "Drawn by <color=green>Woowz11\n</color>From <color=purple>[House M.D.]",
                 "0_zzz_extrahumans_housemd_house",
                 "Human",
                 "Old Blood Eye",
                 "audio_2023-04-13_16-13-01",
                 (Instance) =>
             {

                 var skin = ModAPI.LoadTexture("sprites/doctor.png");
                 var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
                 var bone = ModAPI.LoadTexture("sprites/Skala.png");

                 var person = Instance.GetOrAddComponent<PersonBehaviour>();

                 person.SetBodyTextures(skin, flesh, bone, 1);
                 BloodEye.SetHumanNewNeck(Instance);
                 BloodEye.SetHumanHeight(Instance, 1.88f);
                 for (int i = 0; i < person.Limbs.Length; i++)
                 {
                     if (person.Limbs[i].transform.parent.name == "BackLeg" && (person.Limbs[i].name == "Foot" || person.Limbs[i].name == "LowerLeg"))
                     {
                         person.Limbs[i].InitialHealth = 0;
                         person.Limbs[i].Health = 0;
                         person.Limbs[i].gameObject.AddComponent<DontRottenLimbBut>().WhenThisLimbDeathStartRotten = person.transform.Find("BackLeg").Find("UpperLeg").GetComponent<LimbBehaviour>();
                     }
                 }
                 BloodEye.MakeNewBonesAngles(Instance);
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
                BloodEye.MakeNewBonesAngles(Instance);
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
                 "Android R-460",
                 "From <color=yellow>[Blood Eye 2]",
                 "01_android",
                 "Android",
                 "Old Blood Eye",
                 "nazarcock",
                 (Instance) =>
             {

                 var skin = ModAPI.LoadTexture("sprites/nazarobolochka.png");
                 var flesh = ModAPI.LoadTexture("sprites/nazarmyasnoy.png");
                 var bone = ModAPI.LoadTexture("sprites/nazararmatura.png");

                 var person = Instance.GetOrAddComponent<PersonBehaviour>();

                 person.SetBodyTextures(skin, flesh, bone, 1);
                 BloodEye.SetHumanNewNeck(Instance);

             });

            ModAPIRegister(
                 "Wooden Android",
                 "From <color=yellow>[Blood Eye 4]",
                 "01_old_android_wod",
                 "Android",
                 "Old Blood Eye",
                 "woody",
                 (Instance) =>
             {

                 var skin = ModAPI.LoadTexture("sprites/woodSKIN.png");
                 var flesh = ModAPI.LoadTexture("sprites/woodMEAT.png");
                 var bone = ModAPI.LoadTexture("sprites/woodSKELETON.png");

                 var person = Instance.GetOrAddComponent<PersonBehaviour>();

                 person.SetBodyTextures(skin, flesh, bone, 1);
                 BloodEye.SetHumanNewNeck(Instance);
                 BloodEye.SetHumanHeight(Instance, 2f);

                 for (int i = 0; i < person.Limbs.Length; i++)
                 {
                     person.Limbs[i].gameObject.AddComponent<WoodenBot>();
                     person.Limbs[i].GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Wood");
                     person.Limbs[i].GetComponent<SkinMaterialHandler>().ShouldGlowWhenHot = false;
                     GameObject.Destroy(person.Limbs[i].GetComponent<AndroidSparkCreator>());
                     person.Limbs[i].GetComponent<LimbBehaviour>().BloodDecal = BloodDecal;
                 }
                 person.SetBruiseColor(134, 115, 98);
                 person.SetSecondBruiseColor(82, 70, 61);
                 person.SetThirdBruiseColor(47, 41, 35);

             });

            ModAPIRegister(
                 "AR15",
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
                 FirearmBehaviour fab = Instance.GetOrAddComponent<FirearmBehaviour>();
                 fab.FireDelay = 0.05f;
                 fab.AutomaticFireInterval = 0.35f;
                 Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                 Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);

             });

            ModAPIRegister(
                "Gorse",
                "<size=95%><b>Skin</b> From <color=yellow>[<color=purple>Unfinished</color> Blood eye retexture]</color></size>\n<b>Meat & Skeleton</b> Drawn by <color=green>Woowz11",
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
                "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 1]\n</color>And from <color=yellow>[Old Blood Eye 2]\n</color>And from<color=yellow> [Blood Eye 2]\n</color>And from<color=yellow> [Blood Eye 4]",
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
                        ModAPI.LoadSprite("sprites/bit.png"),

                   };

            });

            ModAPIRegister(
                "Golf stick",
                "From <color=yellow>[Blood Eye 4]",
                "2_Golfstick",
                "Baseball Bat",
                "Old Blood Eye",
                "makegolf",
                (Instance) =>
            {
                BloodEye.Make_new_collider(Instance, ModAPI.LoadSprite("sprites/golph.png"), ModAPI.LoadSprite("sprites/golphCal.png", 10f));
                Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/golph.png");
                Instance.AddComponent<MakeArmHingeRotation>();
                var phys = Instance.GetComponent<PhysicalBehaviour>();

                phys.HoldingPositions = new[]
                {
                            new Vector3(-0.1f, 0.45f)
                };

                var prop = ModAPI.FindPhysicalProperties("Metal");
                prop.SparksOnSlide = false;
                phys.Properties = prop;
                Instance.GetComponent<Rigidbody2D>().centerOfMass = new Vector2(0, -0.45f);
                

            });

            ModAPIRegister(
                "Metal Baseball Bat",
                "From <color=yellow>[Blood Eye 3]",
                "2_baseball_m",
                "Baseball Bat",
                "Old Blood Eye",
                "metal_and_rock_batman",
                (Instance) =>
            {

                Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/baseballiron.png");
                var phys = Instance.GetComponent<PhysicalBehaviour>();
                var prop = ModAPI.FindPhysicalProperties("Metal");
                prop.SparksOnSlide = false;
                phys.Properties = prop;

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
                 "From<color=yellow> [Blood Eye 2]\n</color>And Drawn by <color=green>Woowz11",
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
                        ModAPI.LoadSprite("sprites/garrysmod.png"),
                        ModAPI.LoadSprite("sprites/NOVIY_BALLON_S_GELIEM.png"),/*fix bug (don't showing when spawned)*/

                       };
                 int rand = UnityEngine.Random.Range(0, Instance.GetComponent<RandomSpriteBehaviour>().sprites.Length);
                 Instance.GetComponent<SpriteRenderer>().sprite = Instance.GetComponent<RandomSpriteBehaviour>().sprites[rand];
                 Instance.GetComponent<RandomSpriteBehaviour>().chosenIndex = rand;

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
                Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.1f;
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
                GameObject childObject = null;
                if (Instance.transform.Find(Instance.name + "_glow") == null)
                {
                    childObject = new GameObject(Instance.name + "_glow");

                }
                else
                {
                    childObject = Instance.transform.Find(Instance.name + "_glow").gameObject;
                }
                childObject.transform.SetParent(Instance.transform);
                childObject.transform.localPosition = Vector2.zero;
                childObject.transform.localScale = Vector2.one;
                childObject.transform.localRotation = Quaternion.Euler(0, 0, 0);
                SpriteRenderer childSprite = childObject.GetOrAddComponent<SpriteRenderer>();
                childSprite.sprite = ModAPI.LoadSprite("sprites/baloncyber_glow.png");
                childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                childSprite.sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                childObject.GetOrAddComponent<Optout>();



            });

            ModAPIRegister(
                "AK-47",
                "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 2]\n</color>And from <color=yellow>[<color=purple>Unfinished</color> Blood eye retexture]",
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
                        ModAPI.LoadSprite("sprites/ak.png"),
                   };
                Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
                FirearmBehaviour fab = Instance.GetOrAddComponent<FirearmBehaviour>();
                fab.FireDelay = 0.05f;
                Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);

            });

            ModAPIRegister(
               "Crystal",
               "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 2]\n</color>And from <color=yellow>[Alpha Blood Eye 1]",
               "1_zzz_scherbenwerfer_crystal",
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
               Instance.GetComponent<PhysicalBehaviour>().ReflectsLasers = true;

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

                var skin = ModAPI.LoadTexture("sprites/MNW_skin_0.png");
                var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
                var bone = ModAPI.LoadTexture("sprites/Skala.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);
                BloodEye_RandomTexturesEntity_BLOODEYE x = null;
                if (!Instance.TryGetComponent<BloodEye_RandomTexturesEntity_BLOODEYE>(out x))
                {
                    x = Instance.GetOrAddComponent<BloodEye_RandomTexturesEntity_BLOODEYE>();
                    x.sprite = BloodEye.GetRandomSkinSprite(true, ModAPI.LoadSprite("sprites/Scientist.png"));
                }
                BloodEye.SetHumanNewNeck(Instance);
                BloodEye.MakeNewBonesAngles(Instance);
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

               var skin = ModAPI.LoadTexture("sprites/MNW_skin_0.png");
               var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
               var bone = ModAPI.LoadTexture("sprites/Skala.png");

               var person = Instance.GetOrAddComponent<PersonBehaviour>();

               person.SetBodyTextures(skin, flesh, bone, 1);
               BloodEye_RandomTexturesEntity_BLOODEYE x = null;
               if (!Instance.TryGetComponent<BloodEye_RandomTexturesEntity_BLOODEYE>(out x))
               {
                   x = Instance.GetOrAddComponent<BloodEye_RandomTexturesEntity_BLOODEYE>();
                   x.sprite = BloodEye.GetRandomSkinSprite(true, ModAPI.LoadSprite("sprites/go_make_new_peoples.png"));
               }
               BloodEye.SetHumanNewNeck(Instance);
               BloodEye.MakeNewBonesAngles(Instance);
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
                BloodEye_RandomTexturesEntity_BLOODEYE x = null;
                if (!Instance.TryGetComponent<BloodEye_RandomTexturesEntity_BLOODEYE>(out x))
                {
                    x = Instance.GetOrAddComponent<BloodEye_RandomTexturesEntity_BLOODEYE>();
                    x.sprite = BloodEye.GetRandomSkinSprite(false);
                }

                BloodEye.SetHumanNewNeck(Instance);
                BloodEye.MakeNewBonesAngles(Instance);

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
                 FirearmBehaviour fab = Instance.GetOrAddComponent<FirearmBehaviour>();
                 fab.FireDelay = 0.05f;
                 fab.InitialInaccuracy = 0.5f;
                 Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                 Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);
                 fab.Automatic = true;
                 fab.AutomaticFireInterval = 1;

             });

            ModAPIRegister(
                "PavkaLakar <color=#545454>(Author)</color>",
                "Drawn by <color=red>PavkaLakar\n</color>From <color=purple>[Real Life]",
                "0_zzz_extrahumans_0author_pavka",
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
                            ModAPI.LoadTexture("sprites/voenkomat.png"),
                            ModAPI.LoadTexture("sprites/pavel_kak_ego_na_angliiskom.png"),
                };
                Instance.GetComponent<MultipleSpriteHumanBehaviour>().Textures_m = new Texture2D[]
    {
                            ModAPI.LoadTexture("sprites/Tomato.png"),
                            ModAPI.LoadTexture("sprites/Tomato.png"),
                            ModAPI.LoadTexture("sprites/Tomato.png"),
                            ModAPI.LoadTexture("sprites/Tomato.png"),
                            ModAPI.LoadTexture("sprites/Tomato.png"),
    };
                Instance.GetComponent<MultipleSpriteHumanBehaviour>().Textures_s = new Texture2D[]
    {
                            ModAPI.LoadTexture("sprites/Skala.png"),
                            ModAPI.LoadTexture("sprites/Skala.png"),
                            ModAPI.LoadTexture("sprites/Skala.png"),
                            ModAPI.LoadTexture("sprites/Skala.png"),
                            ModAPI.LoadTexture("sprites/Skala.png"),
    };
                BloodEye.SetHumanHeight(Instance, 1.81f);
                BloodEye.SetHumanNewNeck(Instance);
                BloodEye.MakeNewBonesAngles(Instance);
            });

            ModAPIRegister(
                "Have a nice day. </color>",
                "Drawn by <color=#545454>Have a nice day.\n</color>From <color=purple>[Real Life <color=#545454>(Friend Autors)</color>]",
                "0_zzz_extrahumans_0authorz_friends_haveaniceday",
                "Human",
                "Old Blood Eye",
                "day",
                (Instance) =>
            {

                var skin = ModAPI.LoadTexture("sprites/chel_kotoriy_ydalil_mou_avatarky.png");
                var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
                var bone = ModAPI.LoadTexture("sprites/Skala.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();
                person.SetBodyTextures(skin, flesh, bone, 1);

                BloodEye.SetHumanHeight(Instance, 1.61f);
                BloodEye.SetHumanNewNeck(Instance);
                BloodEye.MakeNewBonesAngles(Instance);
            });

            ModAPIRegister(
                "Zvshka </color>",
                "Drawn by <color=green>Woowz11\n</color>From <color=purple>[Real Life <color=#545454>(Friend Autors)</color>]",
                "0_zzz_extrahumans_0authorz_friends_zvs",
                "Human",
                "Old Blood Eye",
                "DIROL",
                (Instance) =>
            {

                var skin = ModAPI.LoadTexture("sprites/orbit.png");
                var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
                var bone = ModAPI.LoadTexture("sprites/Skala.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();
                person.SetBodyTextures(skin, flesh, bone, 1);

                BloodEye.SetHumanHeight(Instance, 1.81f);
                BloodEye.SetHumanNewNeck(Instance);
                BloodEye.MakeNewBonesAngles(Instance);
            });

            ModAPIRegister(
                "Troll Bebra </color>",
                "Drawn by <color=green>Woowz11\n</color>From <color=purple>[Real Life <color=#545454>(Friend Autors)</color>]",
                "0_zzz_extrahumans_0authorz_friends_troll",
                "Human",
                "Old Blood Eye",
                "Danya",
                (Instance) =>
            {

                var skin = ModAPI.LoadTexture("sprites/daniil.png");
                var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
                var bone = ModAPI.LoadTexture("sprites/Skala.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();
                person.SetBodyTextures(skin, flesh, bone, 1);

                BloodEye.SetHumanHeight(Instance, 1.70f);
                BloodEye.SetHumanNewNeck(Instance);
                BloodEye.MakeNewBonesAngles(Instance);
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

               var skin = ModAPI.LoadTexture("sprites/MNW_skin_0.png");
               var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
               var bone = ModAPI.LoadTexture("sprites/Skala.png");

               var person = Instance.GetOrAddComponent<PersonBehaviour>();

               person.SetBodyTextures(skin, flesh, bone, 1);
               BloodEye_RandomTexturesEntity_BLOODEYE x = null;
               if (!Instance.TryGetComponent<BloodEye_RandomTexturesEntity_BLOODEYE>(out x))
               {
                   x = Instance.GetOrAddComponent<BloodEye_RandomTexturesEntity_BLOODEYE>();
                   x.sprite = BloodEye.GetRandomSkinSprite(true, ModAPI.LoadSprite("sprites/dyadya vanya.png"));
               }
               BloodEye.SetHumanNewNeck(Instance);
               BloodEye.MakeNewBonesAngles(Instance);
           });

            ModAPIRegister(
                "Desert Eagle",
                "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 1]\n</color>And Drawn by <color=green>Woowz11",
                "1_pistols_deserteagle",
                "Handcannon",
                "Old Blood Eye",
                "dig",
                (Instance) =>
            {

                GameObject.Destroy(Instance.GetComponent<RandomSpriteBehaviour>());

                ModAPI.KeepExtraObjects();
                var Slide = Instance.transform.Find("Slide");
                Slide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/d_s.png");
                Slide.localPosition = new Vector3(0, 0.0857f, 0);
                BloodEye.SetValue("startPos", new Vector3(0, 0.0855f, 0), Slide.GetComponent<TranslationAnimationBehaviour>());
                Slide.GetComponent<TranslationAnimationBehaviour>().Multiplier = -0.07f;
                Slide.GetComponent<TranslationAnimationBehaviour>().Duration = 0.125f;
                GameObject.Destroy(Slide.GetComponent<RandomSpriteChildBehaviour>());
                var RSB = Instance.AddComponent<RandomSpriteBehaviour>();
                RSB.sprites = new Sprite[]
                {
                        ModAPI.LoadSprite("sprites/deagle.png"),
                        ModAPI.LoadSprite("sprites/dragodig.png"),
                        ModAPI.LoadSprite("sprites/greendick.png"),
                        ModAPI.LoadSprite("sprites/d.png"),

                };
                Instance.GetComponent<RandomSpriteBehaviour>().RefreshOutlineOnChange = false;

                Slide.gameObject.AddComponent<BloodEye_RandomSpriteChildBehaviour>().Sprites = new Sprite[]
               {
                        ModAPI.LoadSprite("sprites/deagle_s.png"),
                        ModAPI.LoadSprite("sprites/dragodig_s.png"),
                        ModAPI.LoadSprite("sprites/greendick_s.png"),
                        ModAPI.LoadSprite("sprites/d_s.png"),
               };
                CreateOutline_BloodEye COBE = Instance.AddComponent<CreateOutline_BloodEye>();
                COBE.AfterOutlineTexture = ModAPI.LoadSprite("sprites/d_out.png");
                COBE.RSB = RSB;

                Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
                FirearmBehaviour fab = Instance.GetOrAddComponent<FirearmBehaviour>();
                fab.FireDelay = 0.05f;
                Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);
                fab.Automatic = true;
                fab.AutomaticFireInterval = 1;

                Cartridge c = UnityEngine.Object.Instantiate(ModAPI.FindCartridge("50 AE"));
                c.Damage = 10f;
                c.ImpactForce = 0.5f;
                c.PenetrationRandomAngleMultiplier = 0.5f;
                c.Recoil = 0.75f;
                c.StartSpeed = 3f;
                fab.Cartridge = c;

                GameObject ShotEffect = Instance.transform.Find("MuzzleSmoke(Clone)").gameObject;
                ShotEffect.transform.Find("FastSmoke").gameObject.SetActive(false);
                ShotEffect.transform.Find("Sparks").gameObject.SetActive(false);
                ShotEffect.transform.Find("GameObject").gameObject.SetActive(false);
                ShotEffect.transform.Find("GameObject (1)").gameObject.SetActive(false);
                ShotEffect.transform.Find("Flash").GetComponent<ParticleSystem>().startSize = 1.5f;
                ShotEffect.transform.Find("Flash").GetComponent<ParticleSystem>().startRotation = 0;
                ShotEffect.transform.Find("Flash").GetComponent<ParticleSystem>().startRotation3D = Vector3.zero;
                ShotEffect.transform.Find("Flash").GetComponent<ParticleSystem>().startLifetime = 2;

                ParticleSystem Light = ShotEffect.transform.Find("SpriteLightFlash").GetComponent<ParticleSystem>();
                Light.startLifetime = 1;
                Light.startSize = 2;
                ParticleSystem.EmissionModule Light_emission = Light.emission;
                Light_emission.burstCount = 2;

                fab.ShotVolume = 5f;
                fab.ShotSounds = new AudioClip[]
                {
                    ModAPI.LoadSound("sounds/deserteagle_shot.wav"),
                    ModAPI.LoadSound("sounds/deserteagle_shot_2.wav"),
                    ModAPI.LoadSound("sounds/deserteagle_shot_3.wav"),
                    ModAPI.LoadSound("sounds/deserteagle_shot_4.wav"),
                    ModAPI.LoadSound("sounds/deserteagle_shot_5.wav"),
                    ModAPI.LoadSound("sounds/deserteagle_shot_6.wav"),
                    ModAPI.LoadSound("sounds/deserteagle_shot_7.wav"),
                };

                BloodEye.ChangeCasingSprite(fab, "casing_default");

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
                FirearmBehaviour fab = Instance.GetOrAddComponent<FirearmBehaviour>();
                fab.FireDelay = 0.05f;
                Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);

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
                FirearmBehaviour fab = Instance.GetOrAddComponent<FirearmBehaviour>();
                fab.FireDelay = 0.05f;
                Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);
                fab.Automatic = true;
                fab.AutomaticFireInterval = 2;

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
               FirearmBehaviour fab = Instance.GetOrAddComponent<FirearmBehaviour>();
               fab.FireDelay = 0.05f;
               Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
               Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);

           });

            ModAPIRegister(
                "Revolver",
                "From <color=yellow>[Old Blood Eye 1]\n</color>And Drawn by <color=green>Woowz11",
                "1_pistols_revolver",
                "Revolver",
                "Old Blood Eye",
                "revolution",
                (Instance) =>
            {

                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/Revolver.png");
                Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                {
                        ModAPI.LoadSprite("sprites/Revolver.png"),
                        ModAPI.LoadSprite("sprites/Revolver_gold.png"),

                };
                Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
                FirearmBehaviour fab = Instance.GetOrAddComponent<FirearmBehaviour>();
                fab.FireDelay = 0.15f;
                Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);
                fab.Automatic = true;
                fab.AutomaticFireInterval = 1;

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
                 "2_knife1_hunter",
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
                 "2.5_dynamite",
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
                 Instance.GetComponent<ExplosiveBehaviour>().MinChargeToExplode = 1;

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
                 var BEPLB = Instance.GetComponent<BloodEye_ProjectileLauncherBehaviour>();
                 BEPLB.ProjectileRandomSpritesIdLauncher = true;
                 BEPLB.IsAutomatic = true;
                 BEPLB.AutomaticInterval = 0.25f;
                 BEPLB.barrelPosition = new Vector2(0.3f, 0.1255f);
                 BEPLB.launchSound = ModAPI.LoadSound("sounds/shhhhh_piiip.wav");/*FIX SOUND*/
                 BEPLB.ScreenShake = 0.25f;
                 BEPLB.projectileLaunchStrength = 10;
                 BEPLB.recoilMultiplier = 0.1f;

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
                 "Brick ",
                 "From <color=yellow>[Blood Eye 4]",
                 "3_bricks",
                 "Brick",
                 "Old Blood Eye",
                 "png",
                 (Instance) =>
             {
                 Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/brick_1.png");
                 Instance.GetOrAddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                 {
                        ModAPI.LoadSprite("texture/brick_1.png"),
                        ModAPI.LoadSprite("texture/brick2.png"),
                        ModAPI.LoadSprite("texture/brick2_1.png"),
                        ModAPI.LoadSprite("texture/brick3_2.png"),

                 };

             });*/

            ModAPIRegister(
                 "Washing machine ",
                 "From <color=yellow>[Blood Eye 4]",
                 "3_washing_machine",
                 "Motorised Wheel",
                 "Old Blood Eye",
                 "washington",
                 (Instance) =>
             {
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/gowatercol.png", 10f);
        foreach (var ColliderBoxDeleteVar in Instance.GetComponents<Collider2D>())
        {
            GameObject.Destroy(ColliderBoxDeleteVar);
        }
        Instance.FixColliders();
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/gowater.png");
        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 55 * 0.028f;
        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 55 * 0.028f;
        var phys = Instance.GetComponent<PhysicalBehaviour>();
        var prop = ModAPI.FindPhysicalProperties("Metal");

        phys.Properties = prop;
        Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        var child = Instance.transform.GetChild(0);
        child.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/cylcol.png", 10f);
        foreach (var ColliderBoxDeleteVa2r in child.GetComponents<Collider2D>())
        {
            GameObject.Destroy(ColliderBoxDeleteVa2r);
        }
        child.gameObject.AddComponent<PolygonCollider2D>();
        child.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/cyl.png");
        child.GetComponent<SpriteRenderer>().sortingLayerName = "Back";
        child.gameObject.GetOrAddComponent<SoapBehaviour>();
        var physchild = child.GetComponent<PhysicalBehaviour>();
        physchild.Properties = prop;
        Instance.GetComponent<CarBehaviour>().MotorSpeed = 200f;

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
                 "debug",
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
                Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/newSword.png");
                foreach (var collider in Instance.GetComponents<Collider2D>())
                {
                    GameObject.Destroy(collider);
                }
                Instance.AddComponent<BoxCollider2D>();
            });

                        ModAPIRegister(
                "Rust Sharp Rod",
                "From <color=yellow>[Blood Eye 2]",
                "2_rustsharprod",
                "Sword",
                "Old Blood Eye",
                "Makereal",
                (Instance) =>
            {
                Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/newSword.png");
                foreach (var collider in Instance.GetComponents<Collider2D>())
                {
                    GameObject.Destroy(collider);
                }
                Instance.AddComponent<BoxCollider2D>();
            });

/*                        ModAPIRegister(
                "Katana",
                "From <color=yellow>[Blood Eye 4]",
                "2_katana",
                "Axe",
                "Old Blood Eye",
                "japan",
                (Instance) =>
            {
          var arm = Instance.transform.GetChild(0).gameObject; 
              var head = Instance.transform.GetChild(0).Find("Axe head").gameObject;

              arm.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/ruchka_col.png",10f);
          arm.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/katana_outline2.png");
              foreach (var ColliderBoxDeleteVar in arm.GetComponents<Collider2D>())
              {
                  GameObject.Destroy(ColliderBoxDeleteVar);
              }
              arm.FixColliders();
              arm.AddComponent<CreateOutline_BloodEye>().AfterOutlineTexture = ModAPI.LoadSprite("sprites/Ruchka.png");

              head.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/copro_col1.png",10f);
          head.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/katana_outline.png");
              foreach (var ColliderBoxDeleteVar in head.GetComponents<Collider2D>())
              {
                  GameObject.Destroy(ColliderBoxDeleteVar);
              }
              head.FixColliders();
              head.AddComponent<CreateOutline_BloodEye>().AfterOutlineTexture = ModAPI.LoadSprite("sprites/lezvie.png");
          head.GetComponent<HingeJoint2D>().autoConfigureConnectedAnchor = false;
              head.GetComponent<PhysicalBehaviour>().InitialMass = 0.3f; 
              head.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.3f;

          arm.AddComponent<CloneIgnoringCollisionFromAnotherGameObject>().CloningCollisions = head;
});*/

 /*                       ModAPIRegister(
                "Shovel",
                "From <color=yellow>[Blood Eye 4]",
                "2_shovel",
                "Sword",
                "Old Blood Eye",
                "sereja",
                (Instance) =>
            {
                Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/bebra.png");
                foreach (var collider in Instance.GetComponents<Collider2D>())
                {
                    GameObject.Destroy(collider);
                }
                Instance.AddComponent<BoxCollider2D>();
                Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.725f;
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.725f;
                Instance.GetComponent<Rigidbody2D>().centerOfMass = new Vector2(0, 0.285f);

            });*/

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
                "From <color=yellow>[Old Blood Eye 1]\n</color>And from <color=yellow>[Blood Eye 2]\n</color>And from <color=yellow>[Blood Eye 4]",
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
                        ModAPI.LoadSprite("sprites/gameball3.png"),
                        ModAPI.LoadSprite("sprites/gameball.png"),
                        ModAPI.LoadSprite("sprites/gameball1.png"),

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
                var BB = Instance.AddComponent<BalloonBehaviour>();
                BB.PhysicalBehaviour = Instance.GetComponent<PhysicalBehaviour>();
                GameObject PE = UnityEngine.Object.Instantiate(BalloonPoppedEffect);
                BB.PoppedEffect = PE;
                PE.transform.SetParent(Instance.transform);
                PE.transform.localPosition = Vector2.zero;

            });

            ModAPIRegister(
                 "Large Metal Hammer",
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
                BloodEye.AddLiquidContainerLeakingBehaviour(Instance, PointLiquidTransferBehaviourSaved);

            });

            ModAPIRegister(
                "Text Display",
                "From <color=yellow>[Old Blood Eye 1]\n</color><color=#545454>(Supports TextMeshPro Tags)",
                "5_monitor",
                "Text Display",
                "Old Blood Eye",
                "monitorkypitvnerekhtebesplatno",
                (Instance) =>
            {

                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/monitorASIS.png");
                if (Instance.transform.localScale == new Vector3(-1, 1, 1))
                {
                    Instance.transform.Find("Text").localPosition = new Vector3(Instance.transform.Find("Text").localPosition.x * (-1), Instance.transform.Find("Text").localPosition.y, Instance.transform.Find("Text").localPosition.z);
                    Instance.transform.Find("Text").localScale = new Vector3(Instance.transform.Find("Text").localScale.x * (-1), Instance.transform.Find("Text").localScale.y, Instance.transform.Find("Text").localScale.z);
                }
                string[] RandomString = new string[]
                {
                    /*"�������� ����",*/"Blood Eye",/*"������� ���",*/"Veres Szem","Blodoje","Mata Darah","Ojo de sangre","Occhio al sangue","Asins acs","Kraujo akis","Blutauge","Bloederig Oog","Blodskutt oye","Przekrwione oko","Olho ensanguentado",
                    "Olho de sangue","Ochiul insangerat","Krvou podliate oko","Krvavece oko","Kanll Goz",/*"������� ���",*/"Bloodshot silma","Oeil injecte de sang","Krvave oko","Blodsprangda ogon","Verevaene silm",
                };
                string[] RandomStringExtra = new string[]
                {
                    "<size=200%>","<size=50%>","<size=25%>","<size=75%>",
                };
                BloodEye.SetValue("randomStartStrings", RandomString, Instance.GetComponent<DisplayBehaviour>());
                if (UnityEngine.Random.Range(0, 100) > 95)
                {
                    Color RandomColor = new Color32((byte)UnityEngine.Random.Range(0, 255), (byte)UnityEngine.Random.Range(0, 255), (byte)UnityEngine.Random.Range(0, 255), 255);
                    string rndstring_extra = "";
                    if (UnityEngine.Random.Range(0, 100) > 50)
                    {
                        rndstring_extra = RandomStringExtra[UnityEngine.Random.Range(0, RandomStringExtra.Length - 1)];
                    }
                    string rndstring = rndstring_extra + RandomString[UnityEngine.Random.Range(0, RandomString.Length - 1)];
                    Instance.GetComponent<DisplayBehaviour>().Value = "<color=#" + ColorUtility.ToHtmlStringRGBA(RandomColor) + ">" + rndstring + "</color>";
                    Instance.GetComponent<DisplayBehaviour>().TextMesh.text = "<color=#" + ColorUtility.ToHtmlStringRGBA(RandomColor) + ">" + rndstring + "</color>";
                }
                else
                {
                    string defaultvalue = "<color=red>Default</color> <color=yellow><i>Message</i>!</color>";
                    Instance.GetComponent<DisplayBehaviour>().Value = defaultvalue;
                    Instance.GetComponent<DisplayBehaviour>().TextMesh.text = defaultvalue;
                }
                Instance.transform.Find("Text").GetComponent<TextMeshPro>().fontSizeMax = 3;
                Instance.transform.Find("Text").GetComponent<TextMeshPro>().fontSizeMin = 0;
                Instance.transform.Find("Text").GetComponent<TextMeshPro>().overrideColorTags = false;
                Instance.transform.Find("Text").GetComponent<TextMeshPro>().richText = true;

                var Light = ModAPI.CreateLight(Instance.transform, Color.white);
                var BEDC = Light.gameObject.AddComponent<BloodEye_DisplayColor>();
                BEDC.Light = Light;
                BEDC.TMP = Instance.transform.Find("Text").GetComponent<TextMeshPro>();

            });


            ModAPIRegister(
                "Woowz11 <color=#545454>(Author)</color>",
                "Drawn by <color=green>Woowz11\n</color>From <color=purple>[Real Life]",
                "0_zzz_extrahumans_0author_woowz11",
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
                Instance.GetComponent<MultipleSpriteHumanBehaviour>().Textures_m = new Texture2D[]
                {
                            ModAPI.LoadTexture("sprites/Tomato.png"),
                            ModAPI.LoadTexture("sprites/Tomato.png"),
                            ModAPI.LoadTexture("sprites/Tomato.png"),
                };
                Instance.GetComponent<MultipleSpriteHumanBehaviour>().Textures_s = new Texture2D[]
                {
                            ModAPI.LoadTexture("sprites/Skala.png"),
                            ModAPI.LoadTexture("sprites/Skala.png"),
                            ModAPI.LoadTexture("sprites/Skala.png"),
                };
                BloodEye.SetHumanHeight(Instance, 1.77f);
                BloodEye.SetHumanNewNeck(Instance);
                BloodEye.MakeNewBonesAngles(Instance);
            });

            ModAPIRegister(
                "Stielhandgranate",
                "From <color=yellow>[Old Blood Eye 1]",
                "2.5_grenate_hand",
                "Stielhandgranate",
                "Old Blood Eye",
                "germany",
                (Instance) =>
            {

                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/gitler.png");
                Instance.GetComponent<ExplosiveBehaviour>().MinChargeToExplode = 1;
                Instance.GetComponent<ExplosiveBehaviour>().CanExplodeMultipleTimes = true;
                Instance.GetComponent<ExplosiveBehaviour>().BallisticShrapnelCount = 50;
                Instance.AddComponent<MakeArmHingeRotation>();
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
                    person.Limbs[i].gameObject.GetComponent<SkinMaterialHandler>().AcidProgress = 0.25f;
                }
                BloodEye.SetHumanNewNeck(Instance);
                BloodEye.MakeNewBonesAngles(Instance);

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
                    person.Limbs[i].gameObject.GetComponent<SkinMaterialHandler>().AcidProgress = 0.5f;
                }

                Instance.GetOrAddComponent<MultipleSpriteHumanBehaviour>().person = person;
                Instance.GetComponent<MultipleSpriteHumanBehaviour>().Textures = new Texture2D[]
                {
                            ModAPI.LoadTexture("sprites/zombie.png"),
                            ModAPI.LoadTexture("sprites/zombie2.png"),
                };
                Instance.GetComponent<MultipleSpriteHumanBehaviour>().Textures_m = new Texture2D[]
                {
                            ModAPI.LoadTexture("sprites/Tomato_rat.png"),
                            ModAPI.LoadTexture("sprites/Tomato_rat.png"),
                };
                Instance.GetComponent<MultipleSpriteHumanBehaviour>().Textures_s = new Texture2D[]
                {
                            ModAPI.LoadTexture("sprites/Skala_rat.png"),
                            ModAPI.LoadTexture("sprites/Skala_rat.png"),
                };
                BloodEye.SetHumanNewNeck(Instance);
                BloodEye.MakeNewBonesAngles(Instance);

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
                Instance.AddComponent<MakeArmHingeRotation>();

            });

            ModAPIRegister(
                "Human with Cloths",
                "Drawn by <color=green>Woowz11",
                "0_00human_1",
                "Human",
                "Old Blood Eye",
                "cloths",
                (Instance) =>
            {

                var skin = ModAPI.LoadTexture("sprites/MNW_skin_0.png");
                var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
                var bone = ModAPI.LoadTexture("sprites/Skala.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);
                BloodEye_RandomTexturesEntity_BLOODEYE x = null;
                if (!Instance.TryGetComponent<BloodEye_RandomTexturesEntity_BLOODEYE>(out x))
                {
                    x = Instance.GetOrAddComponent<BloodEye_RandomTexturesEntity_BLOODEYE>();
                    x.sprite = BloodEye.GetRandomSkinSprite(true);
                }
                BloodEye.SetHumanNewNeck(Instance);
                BloodEye.MakeNewBonesAngles(Instance);

            });

            ModAPIRegister(
                "Police Man",
                "Drawn by <color=red>PavkaLakar",
                "0_0human_2",
                "Human",
                "Old Blood Eye",
                "cop",
                (Instance) =>
            {

                var skin = ModAPI.LoadTexture("sprites/MNW_skin_0.png");
                var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
                var bone = ModAPI.LoadTexture("sprites/Skala.png");

                var person = Instance.GetOrAddComponent<PersonBehaviour>();

                person.SetBodyTextures(skin, flesh, bone, 1);
                BloodEye_RandomTexturesEntity_BLOODEYE x = null;
                if (!Instance.TryGetComponent<BloodEye_RandomTexturesEntity_BLOODEYE>(out x))
                {
                    x = Instance.GetOrAddComponent<BloodEye_RandomTexturesEntity_BLOODEYE>();
                    x.sprite = BloodEye.GetRandomSkinSprite(true, ModAPI.LoadSprite("sprites/COP.png"));
                }
                BloodEye.SetHumanNewNeck(Instance);
                BloodEye.MakeNewBonesAngles(Instance);

            });

            ModAPIRegister(
                 "Military",
                 "Drawn by <color=red>PavkaLakar",
                 "0_0human_2_solder",
                 "Human",
                 "Old Blood Eye",
                 "arma",
                 (Instance) =>
             {

                 var skin = ModAPI.LoadTexture("sprites/MNW_skin_0.png");
                 var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
                 var bone = ModAPI.LoadTexture("sprites/Skala.png");

                 var person = Instance.GetOrAddComponent<PersonBehaviour>();

                 person.SetBodyTextures(skin, flesh, bone, 1);
                 BloodEye_RandomTexturesEntity_BLOODEYE x = null;
                 if (!Instance.TryGetComponent<BloodEye_RandomTexturesEntity_BLOODEYE>(out x))
                 {
                     x = Instance.GetOrAddComponent<BloodEye_RandomTexturesEntity_BLOODEYE>();
                     x.sprite = BloodEye.GetRandomSkinSprite(true, ModAPI.LoadSprite("sprites/image.png"));
                 }
                 BloodEye.SetHumanNewNeck(Instance);
                 BloodEye.MakeNewBonesAngles(Instance);
                 Instance.AddComponent<AwayAdrenaline>();

             });

            ModAPIRegister(
                 "Remington 870",
                 "Drawn by <color=green>Woowz11",
                 "1_shotgun_2",
                 "Shotgun",
                 "Old Blood Eye",
                 "yey_shot_in_school",
                 (Instance) =>
             {

                 BloodEye.Make_new_collider(Instance, ModAPI.LoadSprite("sprites/shotgun_KOLYMBAYN.png"), ModAPI.LoadSprite("sprites/shotgun_kolumb_col.png", 10));
                 Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                 Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
                 FirearmBehaviour fab = Instance.GetOrAddComponent<FirearmBehaviour>();
                 fab.FireDelay = 0.2f;
                 fab.InitialInaccuracy = 0.2f;
                 fab.BulletsPerShot = 8;
                 Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                 Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);
                 fab.Automatic = true;
                 fab.AutomaticFireInterval = 1;
                 fab.barrelPosition = new Vector2(0.5f, 0.11f);

                 Cartridge c = UnityEngine.Object.Instantiate(fab.Cartridge);
                 c.Damage = 20;
                 c.ImpactForce = 1;
                 c.StartSpeed = 0.3f;
                 fab.Cartridge = c;

             });

            ModAPIRegister(
                "MP-40",
                "<size=90%>Drawn by <color=green>Woowz11 <color=yellow>[<color=purple>Unfinished</color> PSK Redux]</size>",
                "1_sub_gun_2",
                "Submachine Gun",
                "Old Blood Eye",
                "0",
                (Instance) =>
            {

                BloodEye.Make_new_collider(Instance, ModAPI.LoadSprite("sprites/mp.png"), ModAPI.LoadSprite("sprites/mp_col.png", 10));
                Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
                FirearmBehaviour fab = Instance.GetOrAddComponent<FirearmBehaviour>();
                fab.FireDelay = 0.05f;
                fab.AutomaticFireInterval = 0.085f;
                fab.barrelPosition = new Vector2(0.38f, 0.11f);
                Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);

                Cartridge c = UnityEngine.Object.Instantiate(ModAPI.FindCartridge("9mm"));
                c.Damage = 0.88f;
                c.ImpactForce = 1f;
                c.Recoil = 0.8f;
                c.PenetrationRandomAngleMultiplier = 1f;
                fab.Cartridge = c;

            });

            ModAPIRegister(
                "Makarov",
                "<size=90%>Drawn by <color=green>Woowz11 <color=yellow>[<color=purple>Unfinished</color> PSK Redux]</size>",
                "1_pistols_makarov",
                "Pistol",
                "Old Blood Eye",
                "russian",
                (Instance) =>
            {

                ModAPI.KeepExtraObjects();
                var Slide = Instance.transform.Find("Slide");
                Slide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/pmm_bolt.png");
                Slide.GetComponent<TranslationAnimationBehaviour>().Duration = 0.1f;
                Slide.localPosition = new Vector3(0, 0.1f, 0);
                BloodEye.SetValue("startPos", new Vector3(0, 0.1f, 0), Slide.GetComponent<TranslationAnimationBehaviour>());
                Slide.GetComponent<TranslationAnimationBehaviour>().Multiplier = -0.07f;

                BloodEye.Make_new_collider(Instance, ModAPI.LoadSprite("sprites/pmm_out.png"), ModAPI.LoadSprite("sprites/pmm_col.png", 10));
                Instance.AddComponent<CreateOutline_BloodEye>().AfterOutlineTexture = ModAPI.LoadSprite("sprites/pmm.png");
                Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();
                Instance.GetOrAddComponent<SpriteRenderer>().sharedMaterial = GlowingMetal;
                FirearmBehaviour fab = Instance.GetOrAddComponent<FirearmBehaviour>();
                fab.FireDelay = 0.2f;
                fab.Automatic = true;
                fab.AutomaticFireInterval = 1f;
                fab.ShotVolume = 5f;
                fab.ShotSounds = new AudioClip[]
                {
                    ModAPI.LoadSound("sounds/makarov_shot.wav"),
                    ModAPI.LoadSound("sounds/makarov_shot_2.wav"),
                    ModAPI.LoadSound("sounds/makarov_shot_3.wav"),
                    ModAPI.LoadSound("sounds/makarov_shot_4.wav"),
                };

                Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);

                Cartridge c = UnityEngine.Object.Instantiate(ModAPI.FindCartridge("9mm"));
                c.Damage = 5f;
                c.ImpactForce = 0.5f;
                c.PenetrationRandomAngleMultiplier = 0.5f;
                c.Recoil = 0.25f;
                c.StartSpeed = 1f;
                fab.Cartridge = c;

                GameObject ShotEffect = Instance.transform.Find("MuzzleSmoke(Clone)").gameObject;
                ShotEffect.transform.Find("FastSmoke").gameObject.SetActive(false);
                ParticleSystem Smoke = ShotEffect.GetComponent<ParticleSystem>();
                Smoke.startSize = 5;
                Smoke.startLifetime = 3;
                Smoke.startRotation = 0;
                ParticleSystem Light = ShotEffect.transform.Find("SpriteLightFlash").GetComponent<ParticleSystem>();
                Light.startLifetime = 1;
                Light.startSize = 2;
                ParticleSystem.EmissionModule Light_emission = Light.emission;
                Light_emission.burstCount = 2;

                BloodEye.ChangeCasingSprite(fab, "casing_russian_default");
                GameObject.Destroy(Instance.GetComponent<ActOnCollide>());
            });

            ModAPIRegister(
                "Mace",
                "From <color=yellow>[Blood Eye 4]",
                "2_mace",
                "Rod",
                "Old Blood Eye",
                "meza",
                (Instance) =>
            {
                BloodEye.Make_new_collider(Instance, ModAPI.LoadSprite("sprites/bylova1.png"), ModAPI.LoadSprite("sprites/bylova.png", 10));
                Instance.GetComponent<PhysicalBehaviour>().InitialMass = 1f;
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                Instance.AddComponent<MakeArmHingeRotation>();
                Instance.GetComponent<Rigidbody2D>().centerOfMass = new Vector2(0, 0.285f);
            });

            ModAPIRegister(
                "Combat Hammer",
                "Drawn by <color=green>Woowz11",
                "2_hammer_combat",
                "Rod",
                "Old Blood Eye",
                "madnesscombat",
                (Instance) =>
            {
                BloodEye.Make_new_collider(Instance, ModAPI.LoadSprite("sprites/hammmmmmmmmmmmer.png"), ModAPI.LoadSprite("sprites/hammmmmmmmmmmmer_col.png", 10));
                Instance.GetComponent<PhysicalBehaviour>().InitialMass = 2f;
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 2f;
                Instance.AddComponent<MakeArmHingeRotation>();
                Instance.GetComponent<Rigidbody2D>().centerOfMass = new Vector2(0, 0.455f);
            });

            ModAPIRegister(
              "Axe",
              "From <color=yellow>[<color=purple>Unfinished</color> Blood eye retexture]</color>",
              "2_axe",
              "Axe",
              "Old Blood Eye",
              "axe",
              (Instance) =>
          {
              Instance.transform.GetChild(0).Find("Axe head").GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/axehead_col.png");
              Instance.transform.GetChild(0).Find("Axe head").gameObject.AddComponent<CreateOutline_BloodEye>().AfterOutlineTexture = ModAPI.LoadSprite("sprites/axehead.png");
              Instance.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/axe_col.png");
              Instance.transform.GetChild(0).gameObject.AddComponent<CloneIgnoringCollisionFromAnotherGameObject>().CloningCollisions = Instance.transform.GetChild(0).Find("Axe head").gameObject;
              Instance.transform.GetChild(0).gameObject.AddComponent<CreateOutline_BloodEye>().AfterOutlineTexture = ModAPI.LoadSprite("sprites/axe.png");
              Instance.transform.GetChild(0).Find("Axe head").GetComponent<HingeJoint2D>().autoConfigureConnectedAnchor = false;
              Instance.transform.GetChild(0).Find("Axe head").GetComponent<PhysicalBehaviour>().InitialMass = 0.3f;
              Instance.transform.GetChild(0).Find("Axe head").GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.3f;

              //Instance.transform.GetChild(0).gameObject.AddComponent<MakeArmHingeRotation>();
          });

            ModAPIRegister(
              "Fireaxe",
              "From <color=yellow>[<color=purple>Unfinished</color> Bettlescore]</color>",
              "2_fireaxe",
              "Axe",
              "Old Blood Eye",
              "pazharnie",
              (Instance) =>
          {
              Instance.transform.GetChild(0).Find("Axe head").GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/fireaxehead_col.png");
              Instance.transform.GetChild(0).Find("Axe head").gameObject.AddComponent<CreateOutline_BloodEye>().AfterOutlineTexture = ModAPI.LoadSprite("sprites/fireaxe2.png");
              Instance.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/fireaxe_col.png");
              Instance.transform.GetChild(0).gameObject.AddComponent<CloneIgnoringCollisionFromAnotherGameObject>().CloningCollisions = Instance.transform.GetChild(0).Find("Axe head").gameObject;
              Instance.transform.GetChild(0).gameObject.AddComponent<CreateOutline_BloodEye>().AfterOutlineTexture = ModAPI.LoadSprite("sprites/fireaxe.png");
              Instance.transform.GetChild(0).Find("Axe head").GetComponent<HingeJoint2D>().autoConfigureConnectedAnchor = false;
              Instance.transform.GetChild(0).Find("Axe head").GetComponent<PhysicalBehaviour>().InitialMass = 0.3f;
              Instance.transform.GetChild(0).Find("Axe head").GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.3f;

          });

            ModAPIRegister(
                "Weight (1 Ton)",
                "Drawn by <color=green>Woowz11",
                "4_weight_4",
                "1000kg Weight",
                "Old Blood Eye",
                "mass5",
                (Instance) =>
            {
                Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/weight_mass_1000kg.png");
                Instance.GetComponent<PhysicalBehaviour>().InitialMass = 1000 * 0.028f;
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1000 * 0.028f;

                GameObject.Destroy(Instance.GetComponent<PolygonCollider2D>());
                Instance.AddComponent<BoxCollider2D>();
                UnityEngine.Object.Destroy(Instance.GetComponent<RandomSpriteBehaviour>());

            });

            ModAPIRegister(
                "Weight (100 Kilograms)",
                "Drawn by <color=green>Woowz11",
                "4_weight_3",
                "1000kg Weight",
                "Old Blood Eye",
                "mass4",
                (Instance) =>
            {
                Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/weight_mass_100kg.png");
                Instance.GetComponent<PhysicalBehaviour>().InitialMass = 100 * 0.028f;
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 100 * 0.028f;

                GameObject.Destroy(Instance.GetComponent<PolygonCollider2D>());
                Instance.AddComponent<BoxCollider2D>();
                UnityEngine.Object.Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
            });

            ModAPIRegister(
                "Weight (10 Kilograms)",
                "Drawn by <color=green>Woowz11",
                "4_weight_2",
                "1000kg Weight",
                "Old Blood Eye",
                "mass3",
                (Instance) =>
            {
                Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/weight_mass_10kg.png");
                Instance.GetComponent<PhysicalBehaviour>().InitialMass = 10 * 0.028f;
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 10 * 0.028f;

                GameObject.Destroy(Instance.GetComponent<PolygonCollider2D>());
                Instance.AddComponent<BoxCollider2D>();
                UnityEngine.Object.Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
            });

            ModAPIRegister(
                "Weight (1 Kilogram)",
                "Drawn by <color=green>Woowz11",
                "4_weight_1",
                "1000kg Weight",
                "Old Blood Eye",
                "mass2",
                (Instance) =>
            {
                Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/weight_mass_1kg.png");
                Instance.GetComponent<PhysicalBehaviour>().InitialMass = 1 * 0.028f;
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1 * 0.028f;

                GameObject.Destroy(Instance.GetComponent<PolygonCollider2D>());
                Instance.AddComponent<BoxCollider2D>();
                UnityEngine.Object.Destroy(Instance.GetComponent<RandomSpriteBehaviour>());

                var phys = Instance.GetOrAddComponent<PhysicalBehaviour>();
                var prop = ModAPI.FindPhysicalProperties("Metal");
                prop.SparksOnSlide = false;
                phys.Properties = prop;
            });

            ModAPIRegister(
                "Weight (1 Gram)",
                "Drawn by <color=green>Woowz11",
                "4_weight_0",
                "1000kg Weight",
                "Old Blood Eye",
                "mass1",
                (Instance) =>
            {
                Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/weight_mass_1gram.png");
                Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.001f * 0.028f;
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.001f * 0.028f;

                GameObject.Destroy(Instance.GetComponent<PolygonCollider2D>());
                Instance.AddComponent<BoxCollider2D>();
                UnityEngine.Object.Destroy(Instance.GetComponent<RandomSpriteBehaviour>());

                float flip = Instance.transform.localScale.x;
                Instance.transform.localScale = new Vector3(0.4639f * flip, 0.4639f, 0);

                var phys = Instance.GetOrAddComponent<PhysicalBehaviour>();
                var prop = ModAPI.FindPhysicalProperties("Metal");
                prop.SparksOnSlide = false;
                phys.Properties = prop;
            });

            ModAPIRegister(
                "Weight (10 Tons)",
                "Drawn by <color=green>Woowz11",
                "4_weight_5",
                "1000kg Weight",
                "Old Blood Eye",
                "mass6",
                (Instance) =>
            {
                Instance.GetComponent<PhysicalBehaviour>().InitialMass = 10000 * 0.028f;
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 10000 * 0.028f;

                BloodEye.Make_new_collider(Instance, ModAPI.LoadSprite("sprites/weight_mass_10000kg.png"), ModAPI.LoadSprite("sprites/weight_mass_10000kg_col.png", 10));
                UnityEngine.Object.Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
            });

            ModAPIRegister(
                "Weight (100 Tons)",
                "Drawn by <color=green>Woowz11",
                "4_weight_6",
                "1000kg Weight",
                "Old Blood Eye",
                "ass",
                (Instance) =>
            {
                BloodEye.Make_new_collider(Instance, ModAPI.LoadSprite("sprites/weight_mass_100000kg.png"), ModAPI.LoadSprite("sprites/weight_mass_100000kg_col.png", 10));
                Instance.GetComponent<PhysicalBehaviour>().InitialMass = 100000 * 0.028f;
                Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 100000 * 0.028f;

                UnityEngine.Object.Destroy(Instance.GetComponent<RandomSpriteBehaviour>());
            });

            ModAPIRegister(
                "Data Display",
                "Drawn by <color=green>Woowz11\n</color><color=#545454>(If you connect it with a wire to an object, it will display some data about it)",
                "5_monitor_data",
                "Text Display",
                "Old Blood Eye",
                "debug3",
                (Instance) =>
            {

                Instance.GetOrAddComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/datadisplay.png");
                if (Instance.transform.localScale == new Vector3(-1, 1, 1))
                {
                    Instance.transform.Find("Text").localPosition = new Vector3(Instance.transform.Find("Text").localPosition.x * (-1), Instance.transform.Find("Text").localPosition.y, Instance.transform.Find("Text").localPosition.z);
                    Instance.transform.Find("Text").localScale = new Vector3(Instance.transform.Find("Text").localScale.x * (-1), Instance.transform.Find("Text").localScale.y, Instance.transform.Find("Text").localScale.z);
                }
                UnityEngine.Object.Destroy(Instance.GetComponent<DisplayBehaviour>());
                Instance.AddComponent<BloodEye_DataDisplay>().TMP = Instance.transform.Find("Text").GetComponent<TextMeshPro>();
                Instance.transform.Find("Text").GetComponent<TextMeshPro>().fontSizeMax = 3;
                Instance.transform.Find("Text").GetComponent<TextMeshPro>().fontSizeMin = 0;
                Instance.transform.Find("Text").GetComponent<TextMeshPro>().overrideColorTags = false;
                Instance.transform.Find("Text").GetComponent<TextMeshPro>().richText = true;
                Instance.transform.Find("Text").gameObject.SetActive(true);

                var Light = ModAPI.CreateLight(Instance.transform, Color.white);
                var BEDC = Light.gameObject.AddComponent<BloodEye_DisplayColor>();
                BEDC.Light = Light;
                BEDC.TMP = Instance.transform.Find("Text").GetComponent<TextMeshPro>();
            });

            ModAPIRegister(
                "TOZ BM-16",
                "Drawn by <color=green>Woowz11\n</color><size=95%>Get From <color=#E1FFB5>[Ultimate Double Barrel Shotgun Mod]</size>",
                "1_shotgun_double",
                "Shotgun",
                "Old Blood Eye",
                "tozhihihihihi",
                (Instance) =>
            {
                Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);

                int flip = 1;
                if (Instance.transform.lossyScale.x < 0)
                {
                    flip = -1;
                }

                AnimationCurve patronCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0.14f));/*��������� �������� �������� ����� ����������*/
                AnimationCurve gunCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.2f, 0f), new Keyframe(0.3f, -70f), new Keyframe(0.9f, -70f), new Keyframe(1f, 0f));

                BloodEye.Make_new_collider(Instance, ModAPI.LoadSprite("sprites/DBShotgunButt.png"), ModAPI.LoadSprite("sprites/DBShotgun_col.png", 10));

                var Weapon = Instance.transform;

                var casingOld = Instance.transform.Find("BulletCasing(Clone)").gameObject;

                casingOld.SetActive(false);

                GameObject Casing = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/BulletCasing"));
                Casing.transform.parent = Instance.transform;
                Casing.transform.rotation = Weapon.rotation;
                Casing.transform.localRotation = new Quaternion(0f, 0f, 0.8192f, 0.5736f);
                Casing.transform.localPosition = new Vector3(0.3477f, 0.1711f);
                Casing.name = "Shells";
                var CasTex = Casing.GetComponent<ParticleSystemRenderer>();
                CasTex.material.mainTexture = ModAPI.LoadTexture("sprites/casing.png");
                var CasMain = Casing.GetComponent<ParticleSystem>().main;
                CasMain.startSize3D = true;
                CasMain.startSizeXMultiplier = 0.131f;
                CasMain.startSizeYMultiplier = 0.1f;
                CasMain.startSizeZMultiplier = 1f;
                CasMain.startLifetime = 20;
                var CasCollision = Casing.GetComponent<ParticleSystem>().collision;
                CasCollision.radiusScale = 0.06f;
                var CasEmission = Casing.GetComponent<ParticleSystem>().emission;
                CasEmission.burstCount = 2;
                var CasShape = Casing.GetComponent<ParticleSystem>().shape;
                CasShape.meshScale = 0.007f;

                GameObject HammerCenter = new GameObject("HammerCenter");
                HammerCenter.transform.SetParent(Weapon);
                HammerCenter.transform.rotation = Weapon.rotation;
                HammerCenter.transform.localPosition = new Vector3(0.3286f, 0.0571f, 0f);
                HammerCenter.AddComponent<Optout>();

                GameObject Barrels = new GameObject("Barrels");
                Barrels.transform.SetParent(HammerCenter.gameObject.transform);
                Barrels.transform.localPosition = new Vector3(0.3571f, 0.0286f, 0.2f);
                Barrels.layer = LayerMask.NameToLayer("Objects");

                GameObject NewPatron = new GameObject("Patron");
                NewPatron.transform.SetParent(HammerCenter.gameObject.transform);
                NewPatron.transform.rotation = HammerCenter.gameObject.transform.rotation;
                NewPatron.transform.localScale = new Vector3(0.65f, 0.5f, 1f);
                NewPatron.transform.localPosition = new Vector3(0.14f * flip, 0.064f, 0f);
                SpriteRenderer PatronSprite = NewPatron.AddComponent<SpriteRenderer>();
                PatronSprite.sprite = ModAPI.LoadSprite("sprites/casing.png");
                PatronSprite.sortingOrder = -1;
                TranslationAnimationBehaviour anim2 = NewPatron.AddComponent<TranslationAnimationBehaviour>();
                anim2.Duration = 0.2f;
                anim2.DistanceOverTime = patronCurve;
                anim2.Multiplier = flip;
                BloodEye.SetValue("startPos", new Vector3(-0.16f * flip, 0.064f, 0f), anim2);

                BloodEye.Make_new_collider(Barrels, ModAPI.LoadSprite("sprites/Barrels.png"), ModAPI.LoadSprite("sprites/DBShotgun_col_extra.png", 10));

                Barrels.transform.localPosition = new Vector3(0.3571f * flip, 0.0286f, 0.2f);
                Barrels.transform.localScale = new Vector3(1f * flip, 1f, 1f);
                Casing.transform.localScale = new Vector3(1f, 1f, 1f);
                NewPatron.transform.localScale = new Vector3(0.65f * flip, 0.5f, 1f);

                Barrels.transform.rotation = HammerCenter.transform.rotation;
                Barrels.AddComponent<Optout>();
                SpriteRenderer BarrelsSprite = Barrels.GetOrAddComponent<SpriteRenderer>();
                BarrelsSprite.sortingOrder = 0;

                RotationAnimationBehaviour anim = HammerCenter.AddComponent<RotationAnimationBehaviour>();
                anim.Duration = 1.89f;

                anim.DegreeOverTime = gunCurve;

                BloodEye_DoubleBarrelGunBehaviour mainbehaviour = Instance.AddComponent<BloodEye_DoubleBarrelGunBehaviour>();

                mainbehaviour.animation = anim;

                mainbehaviour.ReloadParticles = Casing.GetComponent<ParticleSystem>();

                FirearmBehaviour firearmmy = Instance.GetComponent<FirearmBehaviour>();

                firearmmy.barrelPosition = new Vector2(1.089f, 0.11f);

                PhysicalBehaviour phys = Instance.GetComponent<PhysicalBehaviour>();

                phys.HoldingPositions = new[]
                {
                            new Vector3(0.2f, 0.028571429f),
                            new Vector3(0.514285722f, 0.085714287f)
                };

                mainbehaviour.patronanim = anim2;

                Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/DBShotgun_out.png");
                Instance.AddComponent<CreateOutline_BloodEye>().AfterOutlineTexture = ModAPI.LoadSprite("sprites/DBShotgunButt.png");

                firearmmy.FireDelay = 0.5f;
                //firearmmy.Automatic = true;
                firearmmy.AutomaticFireInterval = 1.5f;

            });

            /*ModAPIRegister(
                 "TEC9 (Pavka posmotri pravda li eto)",
                 "Drawn by <color=green>Woowz11\n</color>Get From <color=#E1FFB5>[VanillaWeapons+ 3]",
                 "1_NEEDCREATETHISSTRING_1",
                 "Pistol",
                 "Old Blood Eye",
                 "debug2",
                 (Instance) =>
             {
                 Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                 Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);

                 var Tec9Slide = Instance.transform.Find("Slide");
                 Tec9Slide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/TEC9_addition.png");

                 Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/TEC9.png");
                 Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.25f, 0.1f);

                 foreach (var c in Instance.GetComponents<Collider2D>())
                 {
                     GameObject.Destroy(c);
                 }
                 Instance.AddComponent<PolygonCollider2D>();
                 Instance.FixColliders();
                 var firearm = Instance.GetComponent<FirearmBehaviour>();
                 Cartridge customCartridge = ModAPI.FindCartridge("50 AE");
                 customCartridge.Damage *= 0.7f;
                 customCartridge.StartSpeed *= 0.1f;
                 customCartridge.PenetrationRandomAngleMultiplier *= 5f;
                 customCartridge.Recoil *= 0.2f;
                 customCartridge.ImpactForce *= 0f;
                 firearm.Cartridge = customCartridge;
                 var phys = Instance.GetComponent<PhysicalBehaviour>();
                 phys.Properties = ModAPI.FindPhysicalProperties("Weapon");
                 phys.TrueInitialMass = 0.10f;
                 phys.InitialMass = 0.10f;
                 phys.rigidbody.mass = 0.10f;

                 firearm.BulletsPerShot = 1;
                 firearm.AutomaticFireInterval = 0.1f;
                 firearm.Automatic = true;
                 firearm.InitialInaccuracy = 0f;

                 ModAPI.KeepExtraObjects();


             });

            ModAPIRegister(
                 "Mauser (Pavka posmotri pravda li eto)",
                 "Drawn by <color=green>Woowz11\n</color>Get From <color=#E1FFB5>[VanillaWeapons+ 3]",
                 "1_NEEDCREATETHISSTRING_2",
                 "Pistol",
                 "Old Blood Eye",
                 "debug2",
                 (Instance) =>
             {
                 Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                 Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);

                 Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/Mauser.png");
                 Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.25f, 0.1f);

                 foreach (var c in Instance.GetComponents<Collider2D>())
                 {
                     GameObject.Destroy(c);
                 }
                 Instance.AddComponent<PolygonCollider2D>();
                 Instance.FixColliders();
                 var firearm = Instance.GetComponent<FirearmBehaviour>();
                 Cartridge customCartridge = ModAPI.FindCartridge("50 AE");
                 customCartridge.Damage *= 2f;
                 customCartridge.StartSpeed *= 0.7f;
                 customCartridge.PenetrationRandomAngleMultiplier *= 5f;
                 customCartridge.Recoil *= 0.2f;
                 customCartridge.ImpactForce *= 0f;
                 firearm.Cartridge = customCartridge;
                 var phys = Instance.GetComponent<PhysicalBehaviour>();
                 phys.Properties = ModAPI.FindPhysicalProperties("Weapon");
                 phys.TrueInitialMass = 0.10f;
                 phys.InitialMass = 0.10f;
                 phys.rigidbody.mass = 0.10f;

                 firearm.BulletsPerShot = 1;
                 firearm.AutomaticFireInterval = 1f;
                 firearm.Automatic = false;
                 firearm.InitialInaccuracy = 0f;
             });

            ModAPIRegister(
                 "Taurus (Pavka posmotri pravda li eto)",
                 "Drawn by <color=green>Woowz11\n</color>Get From <color=#E1FFB5>[VanillaWeapons+ 3]",
                 "1_NEEDCREATETHISSTRING_3",
                 "Pistol",
                 "Old Blood Eye",
                 "debug2",
                 (Instance) =>
             {
                 Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                 Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);

                 var TaurusSlide = Instance.transform.Find("Slide");
                 TaurusSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/Taurus_addition.png");

                 Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/Taurus.png");
                 Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.25f, 0.1f);

                 foreach (var c in Instance.GetComponents<Collider2D>())
                 {
                     GameObject.Destroy(c);
                 }
                 Instance.AddComponent<PolygonCollider2D>();
                 Instance.FixColliders();
                 var firearm = Instance.GetComponent<FirearmBehaviour>();
                 Cartridge customCartridge = ModAPI.FindCartridge("50 AE");
                 customCartridge.Damage *= 0.7f;
                 customCartridge.StartSpeed *= 0.1f;
                 customCartridge.PenetrationRandomAngleMultiplier *= 5f;
                 customCartridge.Recoil *= 0.2f;
                 customCartridge.ImpactForce *= 0f;
                 firearm.Cartridge = customCartridge;
                 var phys = Instance.GetComponent<PhysicalBehaviour>();
                 phys.Properties = ModAPI.FindPhysicalProperties("Weapon");
                 phys.TrueInitialMass = 0.10f;
                 phys.InitialMass = 0.10f;
                 phys.rigidbody.mass = 0.10f;

                 firearm.BulletsPerShot = 1;
                 firearm.AutomaticFireInterval = 1f;
                 firearm.Automatic = false;
                 firearm.InitialInaccuracy = 0f;

                 ModAPI.KeepExtraObjects();
             });

            ModAPIRegister(
                 "Short Revolver (Pavka posmotri pravda li eto)",
                 "Drawn by <color=green>Woowz11\n</color>Get From <color=#E1FFB5>[VanillaWeapons+ 3]",
                 "1_NEEDCREATETHISSTRING_4",
                 "Pistol",
                 "Old Blood Eye",
                 "debug2",
                 (Instance) =>
             {
                 Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                 Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);

                 Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/Short Revolver.png");
                 Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.25f, 0.1f);

                 foreach (var c in Instance.GetComponents<Collider2D>())
                 {
                     GameObject.Destroy(c);
                 }
                 Instance.AddComponent<PolygonCollider2D>();
                 Instance.FixColliders();
                 var firearm = Instance.GetComponent<FirearmBehaviour>();
                 Cartridge customCartridge = ModAPI.FindCartridge("50 AE");
                 customCartridge.Damage *= 2f;
                 customCartridge.StartSpeed *= 0.7f;
                 customCartridge.PenetrationRandomAngleMultiplier *= 5f;
                 customCartridge.Recoil *= 0.2f;
                 customCartridge.ImpactForce *= 0f;
                 firearm.Cartridge = customCartridge;
                 var phys = Instance.GetComponent<PhysicalBehaviour>();
                 phys.Properties = ModAPI.FindPhysicalProperties("Weapon");
                 phys.TrueInitialMass = 0.10f;
                 phys.InitialMass = 0.10f;
                 phys.rigidbody.mass = 0.10f;

                 firearm.BulletsPerShot = 1;
                 firearm.AutomaticFireInterval = 1f;
                 firearm.Automatic = false;
                 firearm.InitialInaccuracy = 0f;

             });

            ModAPIRegister(
                 "P8S (Pavka posmotri pravda li eto)",
                 "Drawn by <color=green>Woowz11\n</color>Get From <color=#E1FFB5>[VanillaWeapons+ 3]",
                 "1_NEEDCREATETHISSTRING_5",
                 "Pistol",
                 "Old Blood Eye",
                 "debug2",
                 (Instance) =>
             {
                 Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                 Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);

                 var P8SSlide = Instance.transform.Find("Slide");
                 P8SSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/P8S_addition.png");

                 Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/P8S.png");
                 Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.25f, 0.1f);

                 foreach (var c in Instance.GetComponents<Collider2D>())
                 {
                     GameObject.Destroy(c);
                 }
                 Instance.AddComponent<PolygonCollider2D>();
                 Instance.FixColliders();
                 var firearm = Instance.GetComponent<FirearmBehaviour>();
                 Cartridge customCartridge = ModAPI.FindCartridge("50 AE");
                 customCartridge.Damage *= 0.7f;
                 customCartridge.StartSpeed *= 0.1f;
                 customCartridge.PenetrationRandomAngleMultiplier *= 5f;
                 customCartridge.Recoil *= 0.2f;
                 customCartridge.ImpactForce *= 0f;
                 firearm.Cartridge = customCartridge;
                 var phys = Instance.GetComponent<PhysicalBehaviour>();
                 phys.Properties = ModAPI.FindPhysicalProperties("Weapon");
                 phys.TrueInitialMass = 0.10f;
                 phys.InitialMass = 0.10f;
                 phys.rigidbody.mass = 0.10f;

                 firearm.BulletsPerShot = 1;
                 firearm.AutomaticFireInterval = 1f;
                 firearm.Automatic = false;
                 firearm.InitialInaccuracy = 0f;

                 ModAPI.KeepExtraObjects();


             });

            ModAPIRegister(
                 "PSD (Pavka posmotri pravda li eto)",
                 "Drawn by <color=green>Woowz11\n</color>Get From <color=#E1FFB5>[VanillaWeapons+ 3]",
                 "1_NEEDCREATETHISSTRING_6",
                 "Pistol",
                 "Old Blood Eye",
                 "debug2",
                 (Instance) =>
             {
                 Instance.transform.Find("ScopeAttachment").gameObject.SetActive(false);
                 Instance.transform.Find("BarrelAttachment").gameObject.SetActive(false);

                 var PSDSlide = Instance.transform.Find("Slide");
                 PSDSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/PSD_addition.png");

                 Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/PSD.png");
                 Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.25f, 0.1f);

                 foreach (var c in Instance.GetComponents<Collider2D>())
                 {
                     GameObject.Destroy(c);
                 }
                 Instance.AddComponent<PolygonCollider2D>();
                 Instance.FixColliders();
                 var firearm = Instance.GetComponent<FirearmBehaviour>();
                 Cartridge customCartridge = ModAPI.FindCartridge("50 AE");
                 customCartridge.Damage *= 0.7f;
                 customCartridge.StartSpeed *= 0.1f;
                 customCartridge.PenetrationRandomAngleMultiplier *= 5f;
                 customCartridge.Recoil *= 0.2f;
                 customCartridge.ImpactForce *= 0f;
                 firearm.Cartridge = customCartridge;
                 var phys = Instance.GetComponent<PhysicalBehaviour>();
                 phys.Properties = ModAPI.FindPhysicalProperties("Weapon");
                 phys.TrueInitialMass = 0.10f;
                 phys.InitialMass = 0.10f;
                 phys.rigidbody.mass = 0.10f;

                 firearm.BulletsPerShot = 1;
                 firearm.AutomaticFireInterval = 1f;
                 firearm.Automatic = false;
                 firearm.InitialInaccuracy = 0f;

                 ModAPI.KeepExtraObjects();



             });*/

                                 ModAPIRegister(
               "Man in hazmat Suit",
               "Drawn by <color=red>PavkaLakar/color> From <color=yellow>[<color=purple>Unfinished</color> Bettlescore]</color>",
               "0_0human_hazmatwhite",
               "Human",
               "Old Blood Eye",
               "hah1",
               (Instance) =>
           {

               var skin = ModAPI.LoadTexture("sprites/MNW_skin_0.png");
               var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
               var bone = ModAPI.LoadTexture("sprites/Skala.png");

               var person = Instance.GetOrAddComponent<PersonBehaviour>();

               person.SetBodyTextures(skin, flesh, bone, 1);
               BloodEye_RandomTexturesEntity_BLOODEYE x = null;
               if (!Instance.TryGetComponent<BloodEye_RandomTexturesEntity_BLOODEYE>(out x))
               {
                   x = Instance.GetOrAddComponent<BloodEye_RandomTexturesEntity_BLOODEYE>();
                   x.sprite = BloodEye.GetRandomSkinSprite(true, ModAPI.LoadSprite("sprites/hazmatmedicskin.png"));
               }
               BloodEye.SetHumanNewNeck(Instance);
               BloodEye.MakeNewBonesAngles(Instance);
           });

            ModAPIRegister(
               "Man in yellow hazmat Suit",
                "Drawn by <color=red>PavkaLakar</color> From <color=yellow>[<color=purple>Unfinished</color> Bettlescore]</color>",
               "0_0human_hazmat",
               "Human",
               "Old Blood Eye",
               "hah21",
               (Instance) =>
           {

               var skin = ModAPI.LoadTexture("sprites/MNW_skin_0.png");
               var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
               var bone = ModAPI.LoadTexture("sprites/Skala.png");

               var person = Instance.GetOrAddComponent<PersonBehaviour>();

               person.SetBodyTextures(skin, flesh, bone, 1);
               BloodEye_RandomTexturesEntity_BLOODEYE x = null;
               if (!Instance.TryGetComponent<BloodEye_RandomTexturesEntity_BLOODEYE>(out x))
               {
                   x = Instance.GetOrAddComponent<BloodEye_RandomTexturesEntity_BLOODEYE>();
                   x.sprite = BloodEye.GetRandomSkinSprite(true, ModAPI.LoadSprite("sprites/hazmatmedic.png"));
               }
               BloodEye.SetHumanNewNeck(Instance);
               BloodEye.MakeNewBonesAngles(Instance);
           });

            ModAPIRegister(
               "",
                "Drawn by <color=red>PavkaLakar</color> From <color=yellow>[<color=purple>Unfinished</color> Bettlescore]</color>",
               "0_0human_hazmat",
               "Human",
               "Old Blood Eye",
               "hah21",
               (Instance) =>
           {

               var skin = ModAPI.LoadTexture("sprites/MNW_skin_0.png");
               var flesh = ModAPI.LoadTexture("sprites/Tomato.png");
               var bone = ModAPI.LoadTexture("sprites/Skala.png");

               var person = Instance.GetOrAddComponent<PersonBehaviour>();

               person.SetBodyTextures(skin, flesh, bone, 1);
               BloodEye_RandomTexturesEntity_BLOODEYE x = null;
               if (!Instance.TryGetComponent<BloodEye_RandomTexturesEntity_BLOODEYE>(out x))
               {
                   x = Instance.GetOrAddComponent<BloodEye_RandomTexturesEntity_BLOODEYE>();
                   x.sprite = BloodEye.GetRandomSkinSprite(true, ModAPI.LoadSprite("sprites/hazmatmedic.png"));
               }
               BloodEye.SetHumanNewNeck(Instance);
               BloodEye.MakeNewBonesAngles(Instance);
           });
        }
        

        public class BloodEye_DisplayColor : MonoBehaviour
        {
            public LightSprite Light;
            public TextMeshPro TMP;
            private bool Broken = false;
            private bool savedBroken = false;

            private bool Disabled = false, savedDisabled = false;

            private string savedvalue;
            public void Update()
            {
                if (this.transform.parent.GetComponent<DamagableMachineryBehaviour>() != null)
                {
                    Broken = this.transform.parent.GetComponent<DamagableMachineryBehaviour>().Destroyed;
                }
                if (this.transform.parent.GetComponent<DisplayBehaviour>() != null)
                {
                    Disabled = !this.transform.parent.GetComponent<DisplayBehaviour>().Activated;
                }
                if (savedBroken != Broken)
                {
                    savedBroken = Broken;
                    UpdateLight(TMP.text);
                }
                if (savedDisabled != Disabled)
                {
                    savedDisabled = Disabled;
                    UpdateLight(TMP.text);
                }
                if (TMP.text != savedvalue)
                {
                    savedvalue = TMP.text;
                    UpdateLight(TMP.text);
                }
            }

            /*public string DeleteTextMeshProTags(string value)
            {
                Regex rich = new Regex(@"<[^>]*>");

                if (rich.IsMatch(value))
                {
                    value = rich.Replace(value, string.Empty);
                }
                return value;
            }*/

            public float GetStringBrightness(string value)
            {
                value = BloodEye.RemoveRichText(value);
                int CountChar0 = 0;
                int CountChar0_25 = 0;
                int CountChar0_5 = 0;
                int CountChar0_75 = 0;
                int CountChar1 = 0;
                int CountAll = value.Count();

                CountChar0 += value.Count(f => f == ' ');
                CountChar0_25 += value.Count(f => f == '.');
                CountChar0_25 += value.Count(f => f == ',');
                CountChar0_25 += value.Count(f => f == "'".ToCharArray()[0]);
                CountChar0_5 += value.Count(f => f == '"');
                CountChar0_5 += value.Count(f => f == '-');
                CountChar0_5 += value.Count(f => f == '_');
                CountChar0_75 += value.Count(f => f == '=');
                CountChar0_5 += value.Count(f => f == '|');
                CountChar0_5 += value.Count(f => f == '+');
                CountChar0_5 += value.Count(f => f == '!');
                CountChar0_75 += value.Count(f => f == '?');
                CountChar0_25 += value.Count(f => f == '`');
                CountChar0_5 += value.Count(f => f == '*');
                CountChar0_5 += value.Count(f => f == 'i');
                CountChar0_75 += value.Count(f => f == 'I');
                CountChar0_5 += value.Count(f => f == ';');
                CountChar0_5 += value.Count(f => f == ':');
                CountChar0_5 += value.Count(f => f == '[');
                CountChar0_5 += value.Count(f => f == ']');
                CountChar0_5 += value.Count(f => f == '(');
                CountChar0_5 += value.Count(f => f == ')');
                CountChar0_5 += value.Count(f => f == '{');
                CountChar0_5 += value.Count(f => f == '}');
                CountChar0_5 += value.Count(f => f == '/');
                CountChar0_25 += value.Count(f => f == '^');
                CountChar0_25 += value.Count(f => f == '~');
                CountChar0_75 += value.Count(f => f == 'c');
                CountChar0_75 += value.Count(f => f == 'C');
                CountChar0_75 += value.Count(f => f == 'o');
                CountChar0_75 += value.Count(f => f == 'O');
                CountChar0_75 += value.Count(f => f == 'u');
                CountChar0_75 += value.Count(f => f == 'U');
                CountChar0_75 += value.Count(f => f == 'Y');
                CountChar0_75 += value.Count(f => f == 'q');
                CountChar0_75 += value.Count(f => f == 'Q');
                CountChar0_5 += value.Count(f => f == 'l');
                CountChar0_75 += value.Count(f => f == 'L');
                CountChar0_75 += value.Count(f => f == '�');/*Rus*/
                CountChar0_75 += value.Count(f => f == '�');/*Rus*/
                CountChar0_75 += value.Count(f => f == '�');/*Rus*/
                CountChar0_75 += value.Count(f => f == '�');/*Rus*/

                CountChar1 = CountAll - (CountChar0 + CountChar0_25 + CountChar0_5 + CountChar0_75);
                float LightBrightnessMax = 30;
                float LightDivider = 10;
                return Mathf.Clamp((CountChar1 + (CountChar0_75 * 0.75f) + (CountChar0_5 * 0.5f) + (CountChar0_25 * 0.25f)) / LightDivider, 0, LightBrightnessMax);
            }

            public void UpdateLight(string value)
            {
                float Brightness = ((Broken == false && Disabled == false) ? GetStringBrightness(value) : 0);

                Debug.Log("brig=" + Brightness + "; NoRich=" + BloodEye.RemoveRichText(value) + (Broken == false ? "" : " [Broken!]"));
                Light.Brightness = Brightness;
            }
        }

        public class BloodEye_Tag : MonoBehaviour
        {
            public bool HaveLiquidForIcon = false;

            public BloodContainer BC;
            public PhysicalBehaviour PB;
            public LimbBehaviour LB;
            public float NBM;

            public void Start()
            {
                PB = this.gameObject.GetComponent<PhysicalBehaviour>();
                if (this.gameObject.GetComponent<BloodContainer>() != null)
                {
                    BC = this.gameObject.GetComponent<BloodContainer>();
                }
                if (this.gameObject.GetComponent<LimbBehaviour>() != null)
                {
                    LB = this.gameObject.GetComponent<LimbBehaviour>();
                }

                NBM = PB.BuoyancyModifier;

                if (BC != null && PB.Properties.Buoyancy == 0)
                {
                    var NewProperties = PB.Properties.ShallowClone();
                    NewProperties.Buoyancy = 1;
                    PB.Properties = NewProperties;
                }
            }

            public void FixedUpdate()
            {
                if (PB != null)
                {
                    if (BC != null)
                    {
                        if (LB == null)
                        {
                            PB.BuoyancyModifier = NBM * (1 - BC.ScaledLiquidAmount);
                        }
                        else
                        {
                            var CB = (CirculationBehaviour)BC;
                            PB.BuoyancyModifier = NBM * (LB.Person.OxygenLevel + (Mathf.Clamp(LB.SkinMaterialHandler.RottenProgress - LB.SkinMaterialHandler.AcidProgress, 0, 1)));
                        }
                        if (PB.Wetness >= 0.1f)
                        {
                            if (PB.IsBeingUsedContinuously())
                            {
                                BC.AddLiquid(Liquid.GetLiquid("BLRAW_WATER"), 0.05f);
                            }
                        }
                    }
                }
                if (this.gameObject.GetComponent<FirearmBehaviour>() != null)
                {
                    if (this.gameObject.GetComponent<BloodEye_DoubleBarrelGunBehaviour>() != null)
                    {
                        this.gameObject.GetComponent<FirearmBehaviour>().IgnoreUse = (this.gameObject.GetComponent<BloodEye_DoubleBarrelGunBehaviour>().isBusy || (PB.Wetness >= 0.1f ? true : false));
                    }
                    else
                    {
                        this.gameObject.GetComponent<FirearmBehaviour>().IgnoreUse = (PB.Wetness >= 0.1f ? true : false);
                    }
                }

                if (LB != null)
                {
                    if (LB.Health <= 0)
                    {
                        if (LB.SkinMaterialHandler.RottenProgress == 1)
                        {
                            LB.SkinMaterialHandler.AcidProgress += 0.00005f;
                        }
                        if (PB.Wetness >= 0.1f)
                        {
                            LB.SkinMaterialHandler.RottenProgress += 0.0001f;
                        }
                    }
                    if (this.gameObject.name == "LowerArmFront" || this.gameObject.name == "LowerArm")
                    {
                        if (this.gameObject.GetComponent<FixedJoint2D>() != null && this.gameObject.GetComponent<GripBehaviour>() != null)
                        {
                            float PowerToDrop = 20;
                            if ((Math.Abs(this.gameObject.GetComponent<Rigidbody2D>().velocity.x) + Math.Abs(this.gameObject.GetComponent<Rigidbody2D>().velocity.y)) > PowerToDrop && this.gameObject.GetComponent<LimbBehaviour>().SpeciesIdentity == "Human")
                            {
                                GameObject g = this.gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;
                                this.gameObject.GetComponent<GripBehaviour>().DropObject();
                                g.GetComponent<Rigidbody2D>().velocity = this.gameObject.GetComponent<Rigidbody2D>().velocity;
                            }

                            if (this.gameObject.GetComponent<FixedJoint2D>().connectedBody.gameObject.GetComponent<MakeArmHingeRotation>() != null)
                            {
                                if (this.gameObject.GetComponent<FixedJoint2D>().frequency != 1)
                                {
                                    this.gameObject.GetComponent<FixedJoint2D>().frequency = 1;
                                    this.gameObject.GetComponent<FixedJoint2D>().autoConfigureConnectedAnchor = false;
                                }
                            }
                        }
                    }
                }

            }
        }

        public class BloodEye_AutoLimbReposition : MonoBehaviour
        {
            LimbBehaviour limb;
            public Vector2 AnchorPosition;

            private void Awake()
            {
                limb = this.GetComponent<LimbBehaviour>();
                StartCoroutine("Set");

            }
            IEnumerator Set()
            {
                yield return null;
                AnchorPosition = limb.Joint.connectedAnchor;
            }
            private void Update()
            {
                if (limb.Joint && limb.Joint.autoConfigureConnectedAnchor && limb.Joint.connectedAnchor != AnchorPosition && Time.timeScale < 0.01f)
                {
                    Vector2 Displacement = limb.Joint.connectedBody.gameObject.transform.TransformPoint(AnchorPosition) - limb.Joint.connectedBody.gameObject.transform.TransformPoint(limb.Joint.connectedAnchor);
                    this.transform.position = (Vector2)this.transform.position + Displacement;
                }
            }

        }

        public class BloodEye_DataDisplay : MonoBehaviour
        {
            public TextMeshPro TMP;
            public GameObject DataObject;
            public string StartText = "Connect the wire to the display and the other object to find out some of its variables.";

            public int TypeShow = 0;

            public void Start()
            {
                TMP.text = StartText;
                TMP.color = new Color(0, 0.34f, 0, 1);
                this.gameObject.transform.Find("ModLightPrefab(Clone)").GetComponent<SpriteRenderer>().color = new Color(0, 1, 0, 1);
            }
            public void FixedUpdate()
            {
                if (this.gameObject.GetComponent<DamagableMachineryBehaviour>().Destroyed)
                {
                    if (TMP.gameObject.activeSelf)
                    {
                        TMP.gameObject.SetActive(false);
                    }
                }
                else
                {
                    if (!TMP.gameObject.activeSelf)
                    {
                        TMP.gameObject.SetActive(true);
                    }
                }
                if (this.gameObject.GetComponent<UseWireBehaviour>() != null)
                {
                    DataObject = this.gameObject.GetComponent<DistanceJoint2D>().connectedBody.gameObject;
                }
                else
                {
                    DataObject = null;
                    TMP.text = StartText;
                }
                if (DataObject != null)
                {
                    string StartString = "[" + (TypeShow + 1) + "]";
                    string result = "<color=red>ERROR</color>";
                    if (TypeShow == 0)
                    {
                        result = StartString + "[" + BloodEye.RemoveRichText(DataObject.name.Replace("-BR5", "")).Replace(" ", "_") + "]";
                        if (DataObject.GetComponent<LimbBehaviour>() != null)
                        {
                            result = StartString + "[" + BloodEye.RemoveRichText(DataObject.GetComponent<LimbBehaviour>().Person.gameObject.name.Replace("-BR5", "")).Replace(" ", "_") + "]";
                            PersonBehaviour P = DataObject.GetComponent<LimbBehaviour>().Person;
                            result = result + " (Entity_Health=" + Mathf.Clamp((float)(Math.Round((P.AverageHealth * (100 / 14)) * 10) / 10), 0, 100) + ")";
                        }
                        /*if (DataObject.GetComponent<BloodContainer>()!=null)
                        {
                            BloodContainer BC = DataObject.GetComponent<BloodContainer>();
                        }*/
                    }
                    TMP.text = result;
                }
            }
        }

        public class BloodEyeGlobal : MonoBehaviour
        {
            public Transform DialogContainer;
            public void Start()
            {
                DialogContainer = GameObject.Find("Dialog container").transform;
            }
            public void Update()
            {
                if (DialogContainer.Find("Dialog box(Clone)") != null)
                {
                    Transform DBClone = DialogContainer.Find("Dialog box(Clone)");
                    if (DBClone.Find("InputField (TMP)") != null)
                    {
                        var textmeshpro = DBClone.Find("InputField (TMP)").Find("Text Area").Find("Text").GetComponent<TextMeshProUGUI>();
                        textmeshpro.overrideColorTags = true;
                        textmeshpro.richText = false;
                    }
                }
            }
        }

        public class BloodEye_Notification : MonoBehaviour
        {
            public NotificationControllerBehaviour NCB;
            int OldCount = 0;
            public void Update()
            {
                if (OldCount != (int)BloodEye.GetValue("notificationCount", NCB))
                {
                    OldCount = (int)BloodEye.GetValue("notificationCount", NCB);
                    Color oldcolor = this.gameObject.transform.Find("TextMeshPro Text").GetComponent<TextMeshProUGUI>().color;

                    float NotificationNumber = ((List<GameObject>)BloodEye.GetValue("notificationObjects", NCB)).IndexOf(this.gameObject) + 1;
                    float NotificationMax = (int)NCB.MaximumAllowedNotifications;
                    float AllNotificationsRightNow = Mathf.Clamp(((List<GameObject>)BloodEye.GetValue("notificationObjects", NCB)).Count, 0, NotificationMax);
                    float InvertedNotificationNumber = NotificationMax - Mathf.Clamp(NotificationMax - (NotificationNumber - 1), 0, NotificationMax);
                    float result = ((float)(((float)InvertedNotificationNumber) / (float)NotificationMax)) + ((NotificationMax - Mathf.Clamp(AllNotificationsRightNow - 1, 0, NotificationMax)) / NotificationMax);
                    this.gameObject.transform.Find("TextMeshPro Text").GetComponent<TextMeshProUGUI>().color = new Color(oldcolor.r, oldcolor.g, oldcolor.b, result);
                }
            }
        }

        public class BloodEye_RandomTexturesEntity_BLOODEYE : MonoBehaviour
        {
            public Sprite sprite = null;
            public void Start()
            {
                this.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(sprite.texture, null, null, 1);
            }
        }


        public class BloodEye_DoubleBarrelGunBehaviour : MonoBehaviour
        {
            public bool IgnorUse = true;
            public void Awake()
            {
                this.firearm = base.GetComponent<FirearmBehaviour>();
            }
            private IEnumerator ReloadRoutine()
            {
                if (isBusy)
                {
                    yield break;
                }
                isBusy = true;
                yield return new WaitForSeconds(0.2f);
                animation.Play();
                yield return new WaitForSeconds(0.756f);
                ReloadParticles.Play();
                yield return new WaitForSeconds(0.164f);
                patronanim.Play();
                yield return new WaitForSeconds(0.234f);
                patronanim.Play();
                yield return new WaitForSeconds(0.736f);
                isBusy = false;
                yield break;
            }

            public void Use(ActivationPropagation activation)
            {
                if (base.enabled)
                {
                    base.StartCoroutine(ReloadRoutine());
                }
            }

            public TranslationAnimationBehaviour patronanim;

            public RotationAnimationBehaviour animation;

            public FirearmBehaviour firearm;

            public ParticleSystem ReloadParticles;

            public bool isBusy;
        }


        #region PointLiquidTransferBehaviour
        [RequireComponent(typeof(BloodContainer))]
        public class BloodEye_PointLiquidTransferBehaviour : MonoBehaviour
        {
            private void Awake()
            {
                this.bloodContainer = base.GetComponent<BloodContainer>();
                this.physicalBehaviour = base.GetComponent<PhysicalBehaviour>();
            }

            private void FixedUpdate()
            {
                if (this.physicalBehaviour.IsBeingUsedContinuously())
                {
                    this.Transfer(Time.fixedDeltaTime);
                }
            }

            private void Transfer(float dt)
            {
                float amount = this.UnitsPerSecond * dt;
                Collider2D collider2D = Physics2D.OverlapPoint(this.GetPoint(), this.Layers);
                BloodContainer bloodContainer;
                if (collider2D && collider2D.transform != base.transform && collider2D.TryGetComponent<BloodContainer>(out bloodContainer) && (!bloodContainer.IsFull(0.999f) || bloodContainer.AllowsOverflow))
                {
                    LimbBehaviour limb = null;
                    if (collider2D.TryGetComponent<LimbBehaviour>(out limb))
                    {
                        if (limb.RoughClassification == LimbBehaviour.BodyPart.Head)
                        {
                            this.bloodContainer.TransferTo(amount, bloodContainer, true);
                        }
                    }
                    else
                    {
                        this.bloodContainer.TransferTo(amount, bloodContainer, true);
                    }
                }
            }

            public Vector2 GetPoint()
            {
                Space space = this.Space;
                if (space != Space.World)
                {
                    if (space != Space.Self)
                    {
                    }
                    return base.transform.TransformPoint(this.Point);
                }
                return this.Point;
            }

            [SkipSerialisation]
            public Vector2 Point;

            [SkipSerialisation]
            public Space Space;

            [SkipSerialisation]
            public float UnitsPerSecond = 0.56f;

            [SkipSerialisation]
            public LayerMask Layers;

            [SkipSerialisation]
            public bool OnlyWhileUse = true;

            private BloodContainer bloodContainer;

            private PhysicalBehaviour physicalBehaviour;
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

        public class CloneIgnoringCollisionFromAnotherGameObject : MonoBehaviour
        {
            public GameObject CloningCollisions = null;

            public void Update()
            {
                if (this.gameObject.GetComponent<PhysicalBehaviour>() != null && CloningCollisions != null)
                {
                    if (CloningCollisions.gameObject.GetComponent<PhysicalBehaviour>() != null)
                    {
                        if (BloodEye.GetValue("ignoredColliders", CloningCollisions.gameObject.GetComponent<PhysicalBehaviour>()) != BloodEye.GetValue("ignoredColliders", this.gameObject.GetComponent<PhysicalBehaviour>()))
                        {
                            Debug.Log("CICFAG 3");/*�� ����� ���*/
                            BloodEye.SetValue("ignoredColliders", BloodEye.GetValue("ignoredColliders", CloningCollisions.gameObject.GetComponent<PhysicalBehaviour>()), this.gameObject.GetComponent<PhysicalBehaviour>());
                        }
                    }
                }
            }
        }

        public class BloodEye_ArmToucherHuman : MonoBehaviour
        {
            public DragTool dragTool;
            public HingeJoint2D hingeJoint;
            public bool joined;
            public bool recoil;
            public Collider2D connectedCollider;
            public bool dropOnDeath;
            public Preferences preferences = null;
            public PersonBehaviour personBehaviour;
            private void Awake()
            {
                personBehaviour = gameObject.GetComponent<LimbBehaviour>().Person;
                dragTool = GameObject.FindObjectOfType<DragTool>();
                dropOnDeath = true;
            }
            private void Start()
            {
                hingeJoint = null;
                joined = false;
                recoil = false;
                connectedCollider = null;
            }
            private void Update()
            {
                joined = hingeJoint == null ? false : true;
                if (!personBehaviour.IsAlive() && dropOnDeath)
                {
                    Drop();
                }
                if (connectedCollider == null)
                {
                    Drop();
                }
            }
            private void Use()
            {
                Drop();
            }
            private void Drop()
            {
                if (joined)
                {
                    UnityEngine.Object.Destroy(hingeJoint);
                    if (connectedCollider != null)
                    {
                        Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), connectedCollider, false);
                    }
                    recoil = true;
                    StartCoroutine(Recoil());
                }
            }
            public IEnumerator Recoil()
            {
                yield return new WaitForSeconds(1);
                recoil = false;
            }
            private void OnCollisionEnter2D(Collision2D collision2D)
            {
                if (InputSystem.Held("activateDirect") && !gameObject.GetComponent<GripBehaviour>().isHolding && !recoil && dragTool.ActiveSingleSelected.gameObject == gameObject)
                {
                    if (joined == false && collision2D.gameObject.transform.root != gameObject.transform.root)
                    {
                        joined = true;
                        if (hingeJoint == null)
                        {
                            hingeJoint = gameObject.AddComponent<HingeJoint2D>();
                            hingeJoint.connectedBody = collision2D.rigidbody;
                            var point = transform.InverseTransformPoint(collision2D.contacts[0].point);
                            hingeJoint.anchor = point;
                            hingeJoint.connectedAnchor = point;
                            connectedCollider = collision2D.collider;
                            Physics2D.IgnoreCollision(gameObject.GetComponent<Collider2D>(), connectedCollider, true);
                        }
                    }
                }
            }

        }


        public class AwayAdrenaline : MonoBehaviour
        {
            public void Update()
            {
                this.gameObject.GetComponent<PersonBehaviour>().Consciousness = 1;
                this.gameObject.GetComponent<PersonBehaviour>().ShockLevel = 0;
            }
        }

        public class MakeArmHingeRotation : MonoBehaviour
        {

        }

        public class DontRottenLimbBut : MonoBehaviour
        {
            public LimbBehaviour WhenThisLimbDeathStartRotten = null;
            public void Update()
            {
                if (WhenThisLimbDeathStartRotten != null)
                {
                    if (this.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress > WhenThisLimbDeathStartRotten.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress && !(WhenThisLimbDeathStartRotten.IsDismembered == true || WhenThisLimbDeathStartRotten.Health == 0))
                    {
                        this.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress = WhenThisLimbDeathStartRotten.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress;
                    }
                }
            }
        }

        public class WoodenBot : MonoBehaviour
        {
            private void FixedUpdate()
            {
                if (this.gameObject.GetComponent<SkinMaterialHandler>().IsFleshVisible == false && this.gameObject.GetComponent<SkinMaterialHandler>().IsSkinVisible == false)
                {
                    Debug.Log("SHOW SKELETON");
                }
            }
        }
        public class BloodEye_RandomSpriteChildBehaviour : MonoBehaviour
        {
            private void Update()
            {
                if (thisIndex != this.gameObject.transform.parent.GetComponent<RandomSpriteBehaviour>().chosenIndex)
                {
                    thisIndex = this.gameObject.transform.parent.GetComponent<RandomSpriteBehaviour>().chosenIndex;
                    this.gameObject.GetComponent<SpriteRenderer>().sprite = Sprites[thisIndex];
                }

            }

            public Sprite[] Sprites = new Sprite[0];

            public int thisIndex = -1;
        }

        public class ModStartLater : MonoBehaviour
        {
            private void Start()
            {
                StartMod_Later();
                UnityEngine.Object.Destroy(this);
            }
        }

        public struct BloodEye
        {
            public static void ChangeCasingSprite(FirearmBehaviour FB, string texture)
            {
                GameObject BulletCasing = FB.gameObject.transform.Find("BulletCasing(Clone)").gameObject;
                ParticleSystem Casing = BulletCasing.GetComponent<ParticleSystem>();
                Casing.GetComponent<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("sprites/" + texture + ".png");
                var CasMain = Casing.GetComponent<ParticleSystem>().main;
                CasMain.startLifetime = 20;
                CasMain.startSize = 0.2f;
                CasMain.startSpeed = 4;
            }

            public static string RemoveRichText(string input)
            {
                input = BloodEye.RemoveRichTextDynamicTag(input, "color");

                input = BloodEye.RemoveRichTextTag(input, "b");
                input = BloodEye.RemoveRichTextTag(input, "i");

                input = BloodEye.RemoveRichTextDynamicTag(input, "align");
                input = BloodEye.RemoveRichTextDynamicTag(input, "size");
                input = BloodEye.RemoveRichTextDynamicTag(input, "cspace");
                input = BloodEye.RemoveRichTextDynamicTag(input, "font");
                input = BloodEye.RemoveRichTextDynamicTag(input, "indent");
                input = BloodEye.RemoveRichTextDynamicTag(input, "line-height");
                input = BloodEye.RemoveRichTextDynamicTag(input, "line-indent");
                input = BloodEye.RemoveRichTextDynamicTag(input, "link");
                input = BloodEye.RemoveRichTextDynamicTag(input, "margin");
                input = BloodEye.RemoveRichTextDynamicTag(input, "margin-left");
                input = BloodEye.RemoveRichTextDynamicTag(input, "margin-right");
                input = BloodEye.RemoveRichTextDynamicTag(input, "mark");
                input = BloodEye.RemoveRichTextDynamicTag(input, "mspace");
                input = BloodEye.RemoveRichTextDynamicTag(input, "noparse");
                input = BloodEye.RemoveRichTextDynamicTag(input, "nobr");
                input = BloodEye.RemoveRichTextDynamicTag(input, "page");
                input = BloodEye.RemoveRichTextDynamicTag(input, "pos");
                input = BloodEye.RemoveRichTextDynamicTag(input, "space");
                input = BloodEye.RemoveRichTextDynamicTag(input, "sprite index");
                input = BloodEye.RemoveRichTextDynamicTag(input, "sprite name");
                input = BloodEye.RemoveRichTextDynamicTag(input, "sprite");
                input = BloodEye.RemoveRichTextDynamicTag(input, "style");
                input = BloodEye.RemoveRichTextDynamicTag(input, "voffset");
                input = BloodEye.RemoveRichTextDynamicTag(input, "width");

                input = BloodEye.RemoveRichTextTag(input, "u");
                input = BloodEye.RemoveRichTextTag(input, "s");
                input = BloodEye.RemoveRichTextTag(input, "sup");
                input = BloodEye.RemoveRichTextTag(input, "sub");
                input = BloodEye.RemoveRichTextTag(input, "allcaps");
                input = BloodEye.RemoveRichTextTag(input, "smallcaps");
                input = BloodEye.RemoveRichTextTag(input, "uppercase");

                if (input.Substring(input.Length - 1) == " ")
                {
                    input = input.Remove(input.Length - 1);
                }

                return input;
            }



            private static string RemoveRichTextDynamicTag(string input, string tag)
            {
                int index = -1;
                while (true)
                {
                    index = input.IndexOf($"<{tag}=");
                    if (index != -1)
                    {
                        int endIndex = input.Substring(index, input.Length - index).IndexOf('>');
                        if (endIndex > 0)
                            input = input.Remove(index, endIndex + 1);
                        continue;
                    }
                    input = RemoveRichTextTag(input, tag, false);
                    return input;
                }
            }
            private static string RemoveRichTextTag(string input, string tag, bool isStart = true)
            {
                while (true)
                {
                    int index = input.IndexOf(isStart ? $"<{tag}>" : $"</{tag}>");
                    if (index != -1)
                    {
                        input = input.Remove(index, 2 + tag.Length + (!isStart).GetHashCode());
                        continue;
                    }
                    if (isStart)
                        input = RemoveRichTextTag(input, tag, false);
                    return input;
                }
            }

            public static BindingFlags flags_for_values = BindingFlags.CreateInstance | BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Default | BindingFlags.ExactBinding | BindingFlags.FlattenHierarchy | BindingFlags.GetField | BindingFlags.IgnoreCase | BindingFlags.IgnoreReturn | BindingFlags.InvokeMethod | BindingFlags.PutDispProperty | BindingFlags.OptionalParamBinding | BindingFlags.SuppressChangeType;
            public static void SetValue(string variableName, object newValue, object component)
            {
                FieldInfo field = component.GetType().GetFields(BloodEye.flags_for_values).FirstOrDefault((FieldInfo f) => f.Name == variableName);
                for (int i = 0; i < component.GetType().GetFields(BloodEye.flags_for_values).Length; i++)
                {
                    Debug.Log("VALUE (" + component.GetType() + "): " + component.GetType().GetFields(BloodEye.flags_for_values)[i].Name);
                }
                if (field == null)
                {
                    Debug.LogError("variable not found");
                    return;
                }
                field.SetValue(component, newValue);
            }
            public static void SetValueScript(string variableName, object newValue, Type component)
            {
                FieldInfo field = component.GetFields(BloodEye.flags_for_values).FirstOrDefault((FieldInfo f) => f.Name == variableName);
                if (field == null)
                {
                    Debug.LogError("variable not found");
                    return;
                }
                field.SetValue(component, newValue);
            }
            public static object GetValue(string fieldName, object component)
            {
                FieldInfo field = component.GetType().GetFields(BloodEye.flags_for_values).FirstOrDefault((FieldInfo f) => f.Name == fieldName);
                if (field == null)
                {
                    Debug.LogError("variable not found");
                }
                var result = field.GetValue(component);

                return result;
            }
            public static void MakeNewBonesAngles(GameObject Instance)
            {
                if (Instance.GetComponent<PersonBehaviour>() != null)
                {
                    for (int i = 0; i < Instance.GetComponent<PersonBehaviour>().Limbs.Length; i++)
                    {

                        LimbBehaviour l = Instance.GetComponent<PersonBehaviour>().Limbs[i].GetComponent<LimbBehaviour>();
                        if (l.gameObject.name != "MiddleBody")
                        {
                            if (l.gameObject.GetComponent<HingeJoint2D>().limits.min == -120 && l.gameObject.GetComponent<HingeJoint2D>().limits.max == 0)
                            {
                                l.OriginalJointLimits = new Vector2(-150, 0);
                                JointAngleLimits2D j = l.gameObject.GetComponent<HingeJoint2D>().limits;
                                j.min = -150;
                                l.gameObject.GetComponent<HingeJoint2D>().limits = j;
                            }
                            if (l.gameObject.GetComponent<HingeJoint2D>().limits.min == -30 && l.gameObject.GetComponent<HingeJoint2D>().limits.max == 50)
                            {
                                l.OriginalJointLimits = new Vector2(-30, 70);
                                JointAngleLimits2D j = l.gameObject.GetComponent<HingeJoint2D>().limits;
                                j.max = 70;
                                l.gameObject.GetComponent<HingeJoint2D>().limits = j;
                            }
                            if (l.gameObject.GetComponent<HingeJoint2D>().limits.min == -30 && l.gameObject.GetComponent<HingeJoint2D>().limits.max == 15)
                            {
                                l.OriginalJointLimits = new Vector2(-40, 15);
                                JointAngleLimits2D j = l.gameObject.GetComponent<HingeJoint2D>().limits;
                                j.min = -40;
                                l.gameObject.GetComponent<HingeJoint2D>().limits = j;
                            }
                            if (l.gameObject.GetComponent<HingeJoint2D>().limits.min == -15 && l.gameObject.GetComponent<HingeJoint2D>().limits.max == 30)
                            {
                                l.OriginalJointLimits = new Vector2(-15, 40);
                                JointAngleLimits2D j = l.gameObject.GetComponent<HingeJoint2D>().limits;
                                j.max = 40;
                                l.gameObject.GetComponent<HingeJoint2D>().limits = j;
                            }
                        }

                    }
                }
            }

            public static Sprite AddOverlayTexture(Sprite Down, Sprite Up)
            {
                Sprite result = null;

                Texture2D T2D = new Texture2D(Down.texture.width, Down.texture.height);

                for (int y = 0; y < T2D.height; y++)
                {
                    for (int x = 0; x < T2D.width; x++)
                    {
                        Color DownColor = Down.texture.GetPixel(x, y);
                        Color UpColor = Up.texture.GetPixel(x, y);

                        int r, g, b;
                        r = (int)Math.Round(Math.Round((float)(DownColor.r) * 255f) + (Math.Round((float)(UpColor.r) * 255f) - Math.Round((float)(DownColor.r) * 255f)) * (float)UpColor.a);
                        g = (int)Math.Round(Math.Round((float)(DownColor.g) * 255f) + (Math.Round((float)(UpColor.g) * 255f) - Math.Round((float)(DownColor.g) * 255f)) * (float)UpColor.a);
                        b = (int)Math.Round(Math.Round((float)(DownColor.b) * 255f) + (Math.Round((float)(UpColor.b) * 255f) - Math.Round((float)(DownColor.b) * 255f)) * (float)UpColor.a);

                        Color NewColor = new Color32((byte)r, (byte)g, (byte)b, (byte)((int)Mathf.Clamp((int)Math.Round(DownColor.a * 255) + (int)Math.Round(UpColor.a * 255), 0, 255)));

                        T2D.SetPixel(x, y, NewColor);
                    }
                }
                T2D.Apply();
                T2D.filterMode = FilterMode.Point;

                result = Sprite.Create(T2D, new Rect(0, 0, T2D.width, T2D.height), new Vector2(0.5f, 0.5f), ModAPI.PixelSize);
                result.name = Down.name;

                return result;
            }

            public static Sprite SetColorPixel(Sprite LoadedSprite, Vector2Int position, Color color)
            {
                Sprite result = null;

                Texture2D T2D = new Texture2D(LoadedSprite.texture.width, LoadedSprite.texture.height);
                for (int y = 0; y < T2D.height; y++)
                {
                    for (int x = 0; x < T2D.width; x++)
                    {
                        T2D.SetPixel(x, y, LoadedSprite.texture.GetPixel(x, y));
                    }
                }
                T2D.SetPixel(position.x, position.y, color);

                T2D.Apply();
                T2D.filterMode = FilterMode.Point;

                result = Sprite.Create(T2D, new Rect(0, 0, T2D.width, T2D.height), new Vector2(0.5f, 0.5f), ModAPI.PixelSize);
                result.name = LoadedSprite.name;

                return result;
            }

            public static Sprite GetRandomSkinSprite(bool HaveCloths, Sprite SpecialCloth = null)
            {
                Sprite result = null;

                int Skins_ = 24;
                int Hairs_ = 28;
                int Trysi_ = 4;
                int Extra_ = 19;
                int Boots_ = 15;
                int Pants_ = 15;
                int Short_ = 33;


                List<Sprite> Skins = new List<Sprite>();
                for (int kolvo = 0; kolvo <= Skins_; kolvo++)
                {
                    Skins.Add(ModAPI.LoadSprite("sprites/MNW_skin_" + kolvo + ".png"));
                }
                List<Sprite> Hairs = new List<Sprite>();
                for (int kolvo = 0; kolvo <= Hairs_; kolvo++)
                {
                    Hairs.Add(ModAPI.LoadSprite("sprites/MNW_hair_" + kolvo + ".png"));
                }
                List<Sprite> Trysi = new List<Sprite>();
                for (int kolvo = 0; kolvo <= Trysi_; kolvo++)
                {
                    Trysi.Add(ModAPI.LoadSprite("sprites/MNW_trusi_" + kolvo + ".png"));
                }
                List<Sprite> Extra = new List<Sprite>();
                for (int kolvo = 0; kolvo <= Extra_; kolvo++)
                {
                    Extra.Add(ModAPI.LoadSprite("sprites/MNW_extra_" + kolvo + ".png"));
                }
                List<Sprite> Boots = new List<Sprite>();
                for (int kolvo = 0; kolvo <= Boots_; kolvo++)
                {
                    Boots.Add(ModAPI.LoadSprite("sprites/MNW_boots_" + kolvo + ".png"));
                }
                List<Sprite> Pants = new List<Sprite>();
                for (int kolvo = 0; kolvo <= Pants_; kolvo++)
                {
                    Pants.Add(ModAPI.LoadSprite("sprites/MNW_pants_" + kolvo + ".png"));
                }
                List<Sprite> Short = new List<Sprite>();
                for (int kolvo = 0; kolvo <= Short_; kolvo++)
                {
                    Short.Add(ModAPI.LoadSprite("sprites/MNW_top_" + kolvo + ".png"));
                }
                result = Skins[UnityEngine.Random.Range(0, Skins.Count)];

                if (UnityEngine.Random.Range(0, 100) > 5)
                {
                    result = SetColorPixel(result, new Vector2Int(14, 74), new Color32((byte)UnityEngine.Random.Range(30, 230), (byte)UnityEngine.Random.Range(30, 230), (byte)UnityEngine.Random.Range(30, 230), 255));
                }
                else
                {
                    result = SetColorPixel(result, new Vector2Int(13, 74), new Color32((byte)UnityEngine.Random.Range(30, 230), (byte)UnityEngine.Random.Range(30, 230), (byte)UnityEngine.Random.Range(30, 230), 255));
                }
                if (UnityEngine.Random.Range(0, 100) > 8)
                {
                    result = AddOverlayTexture(result, Hairs[UnityEngine.Random.Range(0, Hairs.Count)]);
                }
                result = AddOverlayTexture(result, Trysi[UnityEngine.Random.Range(0, Trysi.Count)]);
                if (UnityEngine.Random.Range(0, 100) > 65)
                {
                    result = AddOverlayTexture(result, Extra[UnityEngine.Random.Range(0, Extra.Count)]);
                }
                if (UnityEngine.Random.Range(0, 100) > 75)
                {
                    result = AddOverlayTexture(result, Extra[UnityEngine.Random.Range(0, Extra.Count)]);
                }
                if (SpecialCloth == null)
                {
                    if (HaveCloths || UnityEngine.Random.Range(0, 100) > 80)
                    {
                        result = AddOverlayTexture(result, Boots[UnityEngine.Random.Range(0, Boots.Count)]);
                    }
                    if (HaveCloths)
                    {
                        result = AddOverlayTexture(result, Pants[UnityEngine.Random.Range(0, Pants.Count)]);
                        if (UnityEngine.Random.Range(0, 100) > 8)
                        {
                            result = AddOverlayTexture(result, Short[UnityEngine.Random.Range(0, Short.Count)]);
                        }
                    }
                }
                else
                {
                    result = AddOverlayTexture(result, SpecialCloth);
                }

                return result;
            }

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
            #region BloodEyePeople_Test-OLD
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
                //GameObject Arm_R_Bottom = null;

                GameObject Arm_L_Top = Arm_L.transform.Find("UpperArm").gameObject;
                GameObject Arm_L_Middle = Arm_L.transform.Find("LowerArm").gameObject;
                //GameObject Arm_L_Bottom = null;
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
                //GameObject Arm_R_Bottom = null;

                GameObject Arm_L_Top = Arm_L.transform.Find("UpperArm").gameObject;
                GameObject Arm_L_Middle = Arm_L.transform.Find("LowerArm").gameObject;
                //GameObject Arm_L_Bottom = null;
                #endregion

                Set_BloodEye_People_Sprites(Instance, PeopleSprites);

            }

            public static void Make_new_collider(GameObject GO, Sprite orig = null, Sprite Collider = null)
            {
                if (Collider != null)
                {
                    Sprite save = null;
                    save = GO.GetOrAddComponent<SpriteRenderer>().sprite;
                    GO.GetOrAddComponent<SpriteRenderer>().sprite = Collider;
                    if (GO.GetComponents<Collider2D>() != null)
                    {
                        foreach (var OneCollider in GO.GetComponents<Collider2D>())
                        {
                            UnityEngine.Object.Destroy(OneCollider);
                        }
                    }
                    GO.FixColliders();
                    if (orig != null)
                    {
                        GO.GetOrAddComponent<SpriteRenderer>().sprite = orig;
                    }
                    else
                    {
                        GO.GetOrAddComponent<SpriteRenderer>().sprite = save;
                    }
                }
            }
            #endregion

            public static void AddLiquidContainerLeakingBehaviour(GameObject Instance, LiquidContainerLeakingBehaviour LiquidContainerLeakingBehaviourSaved)
            {
                LiquidContainerLeakingBehaviour LCLB = Instance.GetOrAddComponent<LiquidContainerLeakingBehaviour>();
                LCLB.DrainIntensityMultiplier = LiquidContainerLeakingBehaviourSaved.DrainIntensityMultiplier;
                LCLB.VisualPressureMultiplier = LiquidContainerLeakingBehaviourSaved.VisualPressureMultiplier;
                LCLB.HolePrefab = LiquidContainerLeakingBehaviourSaved.HolePrefab;
                LCLB.Source = Instance.GetComponent<FlaskBehaviour>();
                LCLB.SerialisableHoles = LiquidContainerLeakingBehaviourSaved.SerialisableHoles;
                LCLB.HasHoles = LiquidContainerLeakingBehaviourSaved.HasHoles;
            }

            #region Replace_Game_Scripts
            public static void Replace_PointLiquidTransferBehaviour(PointLiquidTransferBehaviour PLT)
            {
                GameObject Instance = PLT.gameObject;
                BloodEye_PointLiquidTransferBehaviour B_PLT = Instance.GetOrAddComponent<BloodEye_PointLiquidTransferBehaviour>();
                B_PLT.Point = PLT.Point;
                B_PLT.Space = PLT.Space;
                B_PLT.UnitsPerSecond = PLT.UnitsPerSecond;
                B_PLT.Layers = PLT.Layers;
                B_PLT.OnlyWhileUse = PLT.OnlyWhileUse;
                UnityEngine.Object.Destroy(PLT);
            }

            [Obsolete]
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
            #endregion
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

        public class BloodEye_Gasoline : Blood
        {
            public new string ID = "BLRAW_GASOLINE";
            public string Name = "Gasoline";
            public Color color = new Color32(168, 130, 58, 82);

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

            public BloodEye_Gasoline() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_Morphine : Blood
        {
            public new string ID = "BLRAW_MORPHINE";
            public string Name = "Morphine";
            public Color color = new Color32(216, 216, 216, 43);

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
                if (circulationBehaviour != null && circulationBehaviour.Limb.SpeciesIdentity != "Android")
                {
                    circulationBehaviour.Limb.Person.AdrenalineLevel = 0f;
                    circulationBehaviour.Limb.Person.ShockLevel = 0f;
                    circulationBehaviour.Limb.Person.PainLevel = 0f;
                    float amount = circulationBehaviour.GetAmount(Liquid.GetLiquid(ID));
                    if (amount > 0.65f)
                    {
                        circulationBehaviour.Limb.Person.Consciousness = 0f;
                    }
                }
            }

            public BloodEye_Morphine() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_Samogon : Blood
        {
            public new string ID = "BLRAW_SAMOGON";
            public string Name = "Samogon";
            public Color color = new Color32(95, 103, 105, 255);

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

            public BloodEye_Samogon() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_Wine : Blood
        {
            public new string ID = "BLRAW_WINE";
            public string Name = "Red Wine";
            public Color color = new Color32(94, 6, 8, 194);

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

            public BloodEye_Wine() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_Champagne : Blood
        {
            public new string ID = "BLRAW_CHAMPAGNE";
            public string Name = "Champagne";
            public Color color = new Color32(229, 207, 142, 74);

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

            public BloodEye_Champagne() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_Cognac : Blood
        {
            public new string ID = "BLRAW_COGNAC";
            public string Name = "Cognac";
            public Color color = new Color32(230, 101, 3, 167);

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

            public BloodEye_Cognac() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_Absinthe : Blood
        {
            public new string ID = "BLRAW_ABSINTHE";
            public string Name = "Absinthe";
            public Color color = new Color32(91, 216, 56, 120);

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

            public BloodEye_Absinthe() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_Whiskey : Blood
        {
            public new string ID = "BLRAW_WHISKEY";
            public string Name = "Whiskey";
            public Color color = new Color32(51, 21, 31, 232);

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

            public BloodEye_Whiskey() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_Beer : Blood
        {
            public new string ID = "BLRAW_BEER";
            public string Name = "Beer";
            public Color color = new Color32(22, 4, 3, 228);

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
                if (circulationBehaviour != null && circulationBehaviour.Limb.SpeciesIdentity == "Human")
                {
                    float amount = circulationBehaviour.GetAmount(Liquid.GetLiquid(ID));
                    if (amount > 0.5f)
                    {

                        circulationBehaviour.Limb.Person.AdrenalineLevel = 0f;
                        circulationBehaviour.Limb.Person.ShockLevel = 0f;
                        circulationBehaviour.Limb.Person.PainLevel = 0f;

                        if (amount > 0.7f)
                        {
                            circulationBehaviour.Limb.Person.Consciousness = 1f;
                        }
                    }
                }
            }

            public BloodEye_Beer() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_Vodka : Blood
        {
            public new string ID = "BLRAW_VODKA";
            public string Name = "Vodka";
            public Color color = new Color32(158, 158, 158, 47);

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
                if (circulationBehaviour != null && circulationBehaviour.Limb.SpeciesIdentity == "Human")
                {
                    float amount = circulationBehaviour.GetAmount(Liquid.GetLiquid(ID));
                    if (amount > 0.3f)
                    {

                        circulationBehaviour.Limb.Person.AdrenalineLevel = 0f;
                        circulationBehaviour.Limb.Person.ShockLevel = 0f;
                        circulationBehaviour.Limb.Person.PainLevel = 0f;

                        if (amount > 0.5f)
                        {
                            circulationBehaviour.Limb.Person.Consciousness = 1f;
                            if (amount > 0.7f)
                            {
                                circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress += 0.0001f;
                            }
                        }
                    }
                }
            }

            public BloodEye_Vodka() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_Alchogol : Blood
        {
            public new string ID = "BLRAW_ALCHOGOL";
            public string Name = "Alcohol";
            public Color color = new Color32(232, 244, 255, 62);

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
                if (circulationBehaviour != null && circulationBehaviour.Limb.SpeciesIdentity == "Human")
                {
                    float amount = circulationBehaviour.GetAmount(Liquid.GetLiquid(ID));
                    if (amount > 0.3f)
                    {
                        circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress += 0.0001f;
                        circulationBehaviour.Limb.Person.AdrenalineLevel = 0f;
                        circulationBehaviour.Limb.Person.ShockLevel = 1f;
                        circulationBehaviour.Limb.Person.PainLevel = 1f;

                        if (amount > 0.5f)
                        {
                            circulationBehaviour.Limb.Person.Consciousness = 1f;
                        }
                    }
                }
            }

            public BloodEye_Alchogol() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_Cancer_Brain : Blood
        {
            public new string ID = "BLRAW_CANCER_BRAIN";
            public string Name = "Brain Cancer";
            public Color color = new Color32(173, 141, 0, 120);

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
                if (circulationBehaviour != null && circulationBehaviour.Limb.SpeciesIdentity != "Android")
                {
                    float amount = circulationBehaviour.GetAmount(Liquid.GetLiquid(ID));
                    if (amount > 0.5f && circulationBehaviour.Limb.HasBrain)
                    {
                        circulationBehaviour.Limb.Person.BrainDamaged = true;
                        if (amount > 0.7f)
                        {
                            circulationBehaviour.Limb.Person.Braindead = true;
                        }
                    }
                }
            }

            public BloodEye_Cancer_Brain() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_Cancer_Skin : Blood
        {
            public new string ID = "BLRAW_CANCER_SKIN";
            public string Name = "Skin Cancer";
            public Color color = new Color32(40, 38, 20, 255);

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
                if (circulationBehaviour != null && circulationBehaviour.Limb.SpeciesIdentity != "Android")
                {
                    float amount = circulationBehaviour.GetAmount(Liquid.GetLiquid(ID));

                    if (amount > 0.3)
                    {
                        if (circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress < 0.25f)
                        {
                            circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress += 0.05f;
                        }
                        if (amount > 0.5)
                        {
                            if (circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress < 0.5f)
                            {
                                circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress += 0.2f;
                            }
                            if (circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().AcidProgress < 0.5f)
                            {
                                circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().AcidProgress += 0.2f;
                            }
                            if (amount > 0.6)
                            {
                                circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress += 0.2f;
                                if (circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().AcidProgress < 0.75f)
                                {
                                    circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().AcidProgress += 0.2f;
                                }
                            }
                        }

                    }
                }
            }

            public BloodEye_Cancer_Skin() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_Cancer_Heart : Blood
        {
            public new string ID = "BLRAW_CANCER_HEART";
            public string Name = "Heart Cancer";
            public Color color = new Color32(81, 17, 0, 255);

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
                if (circulationBehaviour != null && circulationBehaviour.Limb.SpeciesIdentity != "Android")
                {
                    float amount = circulationBehaviour.GetAmount(Liquid.GetLiquid(ID));
                    if (amount > 0.5f)
                    {
                        circulationBehaviour.Limb.Person.Heartbeat -= Mathf.Lerp(0, 1, amount / 2);

                    }
                }
            }

            public BloodEye_Cancer_Heart() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_Cancer_Lungs : Blood
        {
            public new string ID = "BLRAW_CANCER_LUNGS";
            public string Name = "Lung Cancer";
            public Color color = new Color32(119, 74, 84, 255);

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
                if (circulationBehaviour != null && circulationBehaviour.Limb.SpeciesIdentity != "Android")
                {
                    circulationBehaviour.Limb.Person.AdrenalineLevel = 1f;
                    float amount = circulationBehaviour.GetAmount(Liquid.GetLiquid(ID));
                    if (amount > 0.5f && circulationBehaviour.Limb.HasLungs)
                    {
                        circulationBehaviour.Limb.Person.OxygenLevel -= 0.01f;
                        if (amount > 0.7f)
                        {
                            circulationBehaviour.Limb.LungsPunctured = true;
                        }
                    }
                }
            }

            public BloodEye_Cancer_Lungs() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_Cancer_Bones : Blood
        {
            public new string ID = "BLRAW_CANCER_BONES";
            public string Name = "Bone Cancer";
            public Color color = new Color32(119, 105, 55, 255);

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
                if (circulationBehaviour != null && circulationBehaviour.Limb.SpeciesIdentity != "Android")
                {
                    float amount = circulationBehaviour.GetAmount(Liquid.GetLiquid(ID));
                    circulationBehaviour.Limb.ImpactDamageMultiplier = Mathf.Lerp(0, 1, 1 - amount);
                    circulationBehaviour.Limb.BreakingThreshold += amount / 5;


                }
            }

            public BloodEye_Cancer_Bones() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_Cancer_Blood : Blood
        {
            public new string ID = "BLRAW_CANCER_BLOOD";
            public string Name = "Blood Cancer";
            public Color color = new Color32(119, 0, 51, 255);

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
                if (circulationBehaviour != null && circulationBehaviour.Limb.SpeciesIdentity != "Android")
                {
                    float amount = circulationBehaviour.GetAmount(Liquid.GetLiquid(ID));
                    if (amount > 0.5)
                    {
                        if (amount < 0.6)
                        {
                            circulationBehaviour.Limb.Person.Consciousness = 0.125f;
                        }
                        else
                        {
                            circulationBehaviour.Limb.Person.Consciousness = 1f;
                            circulationBehaviour.Limb.Person.AdrenalineLevel = 0f;
                            if (amount > 0.7)
                            {
                                circulationBehaviour.GetComponent<BloodContainer>().RemoveLiquid(Liquid.GetLiquid("BLOOD"), 0.01f);
                                circulationBehaviour.GetComponent<BloodContainer>().AddLiquid(Liquid.GetLiquid("BLRAW_CANCER_HEART"), 0.01f);
                            }
                        }
                        circulationBehaviour.Limb.Person.ShockLevel = 1;

                    }
                }
            }

            public BloodEye_Cancer_Blood() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_L_Water : Blood
        {
            public new string ID = "BLRAW_WATER";
            public string Name = "Water";
            public Color color = new Color32(20, 59, 73, 120);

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
                container.gameObject.GetComponent<PhysicalBehaviour>().Extinguish();
                container.gameObject.GetComponent<PhysicalBehaviour>().burnIntensity = 0f;

                CirculationBehaviour circulationBehaviour = container as CirculationBehaviour;
                if (circulationBehaviour != null && circulationBehaviour.Limb.SpeciesIdentity == "Android" && UnityEngine.Random.value > 0.97f)
                {
                    circulationBehaviour.Limb.PhysicalBehaviour.Charge += 10f;
                }

                if (container.gameObject.GetComponent<PhysicalBehaviour>().Temperature > 50f)
                {
                    container.gameObject.GetComponent<PhysicalBehaviour>().Temperature = container.gameObject.GetComponent<PhysicalBehaviour>().Temperature - 25f;
                }
            }

            public BloodEye_L_Water() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_METHCATHINONE : Blood
        {
            public new string ID = "BLRAW_METHCATHINONE";
            public string Name = "Methcathinone";
            public Color color = new Color32(234, 234, 234, 240);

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
                if (circulationBehaviour != null && circulationBehaviour.Limb.SpeciesIdentity == "Human")
                {
                    circulationBehaviour.Limb.Person.AdrenalineLevel = 0f;
                    circulationBehaviour.Limb.Person.PainLevel = 0f;
                    circulationBehaviour.Limb.Person.ShockLevel = 0f;
                    circulationBehaviour.Limb.Person.Consciousness = 1f;

                }
            }

            public BloodEye_METHCATHINONE() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_Heroine : Blood
        {
            public new string ID = "BLRAW_HEROIN";
            public string Name = "Heroin";
            public Color color = new Color32(195, 176, 161, 213);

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
                if (circulationBehaviour != null && circulationBehaviour.Limb.SpeciesIdentity == "Human")
                {
                    float amount = circulationBehaviour.GetAmount(Liquid.GetLiquid(ID));
                    if (amount > 0)
                    {
                        circulationBehaviour.Limb.Person.AdrenalineLevel = 0f;
                        if (amount > 0.5f)
                        {
                            if (circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress < 0.5f)
                            {
                                circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress += 0.1f;
                            }
                            if (amount > 0.55f)
                            {
                                if (UnityEngine.Random.Range(0, 100) > 85)
                                {
                                    circulationBehaviour.Limb.Person.BrainDamaged = true;
                                }
                                if (amount >= 0.65f)
                                {
                                    if (UnityEngine.Random.Range(0, 100) > 90)
                                    {
                                        circulationBehaviour.Limb.BreakBone();
                                    }
                                    circulationBehaviour.Limb.Damage(amount * 2);
                                    if (amount >= 0.7f)
                                    {
                                        circulationBehaviour.Limb.Person.Heartbeat = 0;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            public BloodEye_Heroine() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_DESOMORPHINE : Blood
        {
            public new string ID = "BLRAW_DESOMORPHINE";
            public string Name = "Desomorphine";
            public Color color = new Color32(229, 110, 13, 255);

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
                if (circulationBehaviour != null && circulationBehaviour.Limb.SpeciesIdentity == "Human")
                {
                    float amount = circulationBehaviour.GetAmount(Liquid.GetLiquid(ID));
                    if (amount > 0)
                    {
                        if (circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress < 0.25f)
                        {
                            circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress += 0.1f;
                        }
                        circulationBehaviour.Limb.Person.AdrenalineLevel = 1f;
                        if (amount > 0.3f)
                        {
                            if (UnityEngine.Random.Range(0, 100) > 95)
                            {
                                circulationBehaviour.Limb.Person.BrainDamaged = true;
                            }
                            if (circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress < 0.5f)
                            {
                                circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress += 0.2f;
                            }
                            circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().AcidProgress += 0.05f;
                            if (amount > 0.5f)
                            {
                                circulationBehaviour.Limb.Person.OxygenLevel -= 0.2f;
                                circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress += 0.1f;
                                if (UnityEngine.Random.Range(0, 100) > 95)
                                {
                                    circulationBehaviour.Limb.BreakBone();
                                }
                            }
                        }

                    }
                }
            }

            public BloodEye_DESOMORPHINE() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_WASTE_LIQUID : Blood
        {
            public new string ID = "BLRAW_WASTE_LIQUID";
            public string Name = "Waste Liquid";
            public Color color = new Color32(34, 45, 26, 221);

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

            public BloodEye_WASTE_LIQUID() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_METHAMPHETAMINE : Blood
        {
            public new string ID = "BLRAW_METHAMPHETAMINE";
            public string Name = "Methamphetamine";
            public Color color = new Color32(48, 162, 204, 120);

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
                if (circulationBehaviour != null && circulationBehaviour.Limb.SpeciesIdentity == "Human")
                {
                    float amount = circulationBehaviour.GetAmount(Liquid.GetLiquid(ID));
                    if (amount > 0)
                    {
                        circulationBehaviour.Limb.Person.AdrenalineLevel = 1f;
                        circulationBehaviour.Limb.Person.Consciousness = 1f;
                        if (amount > 0.5f)
                        {
                            circulationBehaviour.Limb.Person.ShockLevel += 0.05f;
                            if (circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress < 0.5f)
                            {
                                circulationBehaviour.Limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress += 0.1f;
                            }
                            if (amount > 0.6f)
                            {
                                circulationBehaviour.Limb.Person.SetPose(circulationBehaviour.Limb.Person.LinkedPoses[PoseState.BrainDamage]);
                                circulationBehaviour.Limb.Person.Heartbeat = 0;

                            }
                        }

                    }
                }
            }

            public BloodEye_METHAMPHETAMINE() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_L_Zombie : Blood
        {
            public new string ID = "BLRAW_ZOMBIE_LIQUID";
            public string Name = "Zombie Liquid";
            public Color color = new Color32(81, 52, 42, 255);

            public override void OnEnterContainer(BloodContainer container)
            {


            }

            public override void OnExitContainer(BloodContainer container)
            {
            }

            public override void OnEnterLimb(LimbBehaviour limb)
            {
                for (int i = 0; i < limb.Person.Limbs.Length; i++)
                {
                    // Debug.Log("sex");
                    limb.Person.Limbs[i].BloodLiquidType = ID;
                    if (limb.Person.Limbs[i].RoughClassification == LimbBehaviour.BodyPart.Head)
                    {
                        limb.Person.Limbs[i].Person.Braindead = false;
                    }
                    limb.Person.Limbs[i].Person.Heartbeat = 150;
                    limb.Person.Limbs[i].Health = limb.InitialHealth;
                    limb.Person.Limbs[i].Numbness = 0f;
                }
                limb.Person.SetPose(limb.Person.LinkedPoses[PoseState.BrainDamage]);
            }

            public RagdollPose PS;

            public override void OnUpdate(BloodContainer container)
            {
                CirculationBehaviour circulationBehaviour = container as CirculationBehaviour;
                if (circulationBehaviour != null)
                {
                    var limb = circulationBehaviour.Limb;
                    if (limb.SpeciesIdentity == "Human")
                    {
                        if (limb.Person.Heartbeat != 0)
                        {
                            if (!limb.Person.Braindead)
                            {
                                limb.Person.BrainDamaged = false;
                                circulationBehaviour.AddLiquid(Liquid.GetLiquid(ID), Mathf.Max(0f, 1f - circulationBehaviour.GetAmount(Liquid.GetLiquid(ID))));
                                circulationBehaviour.BloodFlow = 1f;
                                circulationBehaviour.BleedingRate = 0f;
                                circulationBehaviour.InternalBleedingIntensity *= 0.5f;
                                limb.Numbness = 0f;
                                circulationBehaviour.IsPump = circulationBehaviour.WasInitiallyPumping;


                                if (limb.HasJoint && limb.Person.AdrenalineLevel < 0.6f)
                                {
                                    limb.Health = limb.InitialHealth;
                                    limb.Numbness = 0f;

                                    if (limb.RoughClassification == LimbBehaviour.BodyPart.Head)
                                    {

                                        limb.Person.ShockLevel = 0f;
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
                                        limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress -= 0.025f;
                                    }
                                    else
                                    {
                                        limb.gameObject.GetComponent<SkinMaterialHandler>().RottenProgress += 0.01f;
                                    }
                                    if (limb.gameObject.GetComponent<SkinMaterialHandler>().AcidProgress < 0.25f)
                                    {
                                        limb.gameObject.GetComponent<SkinMaterialHandler>().AcidProgress += 0.01f;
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
                }
            }

            public BloodEye_L_Zombie() { this.Color = color; }
            public override string GetDisplayName() { return Name; }
        }

        public class BloodEye_L_Saline : Blood
        {
            public new string ID = "BLRAW_SALINE";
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
            public new string ID = "BLRAW_NITROGEN_LIQUID";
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

    public class CreateOutline_BloodEye : MonoBehaviour
    {
        public Sprite AfterOutlineTexture = null;
        public RandomSpriteBehaviour RSB = null;
        private void Start()
        {
            if (RSB == null)
            {
                this.gameObject.GetComponent<SpriteRenderer>().sprite = AfterOutlineTexture;
            }
            else
            {
                this.gameObject.GetComponent<SpriteRenderer>().sprite = AfterOutlineTexture;
                this.gameObject.GetComponent<PhysicalBehaviour>().RefreshOutline();
                int rnd = UnityEngine.Random.Range(0, RSB.sprites.Length);
                RSB.chosenIndex = rnd;
                this.gameObject.GetComponent<SpriteRenderer>().sprite = RSB.sprites[rnd];
            }
            GameObject.Destroy(this);
        }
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
        public Texture2D[] Textures_m = new Texture2D[0];
        public Texture2D[] Textures_s = new Texture2D[0];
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

            person.SetBodyTextures(Textures[texture_count], Textures_m[texture_count], Textures_s[texture_count], 1);

            for (int i = 0; i < person.Limbs.Length; i++)
            {
                person.Limbs[i].gameObject.GetComponent<PhysicalBehaviour>().RefreshOutline();
            }
        }



        public void SetTexture(GameObject limb)
        {
            var m = limb.AddComponent<MSHB_Detail>();
            m.MSHB = this;
            m.person = person;
        }
    }


    public class CategoryCreator_BloodEye
    {
        public static void Create(Sprite CategoryIcon, string name = "New Category", string desc = "", bool first = false)
        {
            CatalogBehaviour manager = UnityEngine.Object.FindObjectOfType<CatalogBehaviour>();
            if (manager.Catalog.Categories.FirstOrDefault((Category c) => c.name == name) == null)
            {
                Category category = ScriptableObject.CreateInstance<Category>();
                category.name = name;
                category.Description = desc;
                category.Icon = CategoryIcon;
                Category[] NewCategories = new Category[manager.Catalog.Categories.Length + 1];
                Category[] categories = manager.Catalog.Categories;
                for (int i = 0; i < categories.Length; i++)
                {
                    if (first)
                    {
                        NewCategories[i + 1] = categories[i];
                        if (i == 0) { NewCategories[i] = category; }
                    }
                    else
                    {
                        NewCategories[i] = categories[i];
                    }
                }
                if (!first)
                {
                    NewCategories[NewCategories.Length - 1] = category;
                }
                manager.Catalog.Categories = NewCategories;
            }
        }
    }
}