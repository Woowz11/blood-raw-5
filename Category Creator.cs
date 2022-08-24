using JetBrains.Annotations;using UnityEngine;using UnityEngine.Events;using System;using System.Collections;using System.Collections.Generic;using System.IO;using Newtonsoft.Json;using TMPro;using UnityEngine.SceneManagement;using UnityEngine.UI;using System.Reflection;using System.Linq;
public class CategoryCreator
{
      public static void Create(Sprite CategoryIcon)
    {

       
        CatalogBehaviour catalogBehaviour = UnityEngine.Object.FindObjectOfType<CatalogBehaviour>();
        if (catalogBehaviour.Catalog.Categories.FirstOrDefault((Category c) => c.name == "Woowz Mods Settings") == null)
        {
             for (int i = 0; i < catalogBehaviour.Catalog.Categories.Length; i++)
            {
                if(catalogBehaviour.Catalog.Categories[i].Description=="Here, different settings to the mods Woowz11"){return;}
                
            }



            Category category = ScriptableObject.CreateInstance<Category>();
            category.name = "Blood Raw 5";
            category.Description = "Here, different settings to the mods Woowz11";
            category.Icon = CategoryIcon;

            Category[] NewCategory = new Category[catalogBehaviour.Catalog.Categories.Length + 1];
            Category[] categories = catalogBehaviour.Catalog.Categories;
            for (int i = 0; i < categories.Length; i++)
            {
                NewCategory[i + 1] = categories[i];
                if(i == 0){NewCategory[i] = category;}
            }
            catalogBehaviour.Catalog.Categories = NewCategory;


        }
    }
}