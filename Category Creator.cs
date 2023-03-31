using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public class CategoryCreator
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