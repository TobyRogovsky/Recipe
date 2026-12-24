using Microsoft.IdentityModel.Protocols;
using NUnit.Framework.Legacy;
using System.Configuration;
using System.Data;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;


namespace RecipeTest
{
    public class RecipeTest
    {
        string connstring =  ConfigurationManager.ConnectionStrings["liveconn"].ConnectionString;
        [SetUp]        
        public void Setup()
        {
            DBManager.SetConnectionString(connstring);
        }

        [Test]
        [TestCase("Test Cookies", 300)]
        [TestCase("Test Smoothie", 150)]
        public void InsertNewRecipe(string recipename, int calories)
        {
            int cuisineID = SQLUtility.GetFirstColumnFirstRowValue("SELECT TOP 1 CuisineID FROM Cuisine");
            Assume.That(cuisineID > 0, "Can't run test, no cuisine in DB");
            int userID = SQLUtility.GetFirstColumnFirstRowValue("SELECT TOP 1 UserID FROM Users");
            Assume.That(userID > 0, "Can't run test, no users in DB");
            string newrecipe = recipename + DateTime.Now.ToString("yyyyMMddHHmmss");
            TestContext.Out.WriteLine("Insert recipe with name = " + newrecipe);
            bizRecipe recipe = new();
            recipe.CuisineID = cuisineID;
            recipe.UserID = userID;
            recipe.RecipeName = newrecipe;
            recipe.Calories = calories;
            recipe.DraftDate = DateTime.Today;
            recipe.Save();
            int newid = SQLUtility.GetFirstColumnFirstRowValue("SELECT RecipeID FROM Recipe WHERE RecipeName = '" + newrecipe + "'");
            int pkID = recipe.RecipeID;
            ClassicAssert.IsTrue(newid > 0, "Recipe was not inserted");
            ClassicAssert.IsTrue(pkID > 0, "Primary key not updated");
            ClassicAssert.IsTrue(pkID == newid, "Primary keys do not match");
            TestContext.Out.WriteLine("Recipe with name = " + newrecipe + " found in DB with pk value = " + newid);
            TestContext.Out.WriteLine("New primary key = " + pkID);
        }


       
        [Test]
        public void EditRecipe()
        {
            int recipeID = GetExistingRecipeID();
            Assume.That(recipeID > 0, "No recipes in DB, can't run test");
            bizRecipe recipe = new();
            recipe.Load(recipeID);
            int calories = recipe.Calories;
            TestContext.Out.WriteLine($"Calories for recipeID {recipeID} is {calories}");
            calories = calories + 1;
            TestContext.Out.WriteLine($"Change calories to {calories}");
            recipe.Calories = calories;
            recipe.Save();
            int newcalories = SQLUtility.GetFirstColumnFirstRowValue($"SELECT Calories FROM Recipe WHERE RecipeID = {recipeID}");
            ClassicAssert.IsTrue(newcalories == calories, $"Calories for recipe {recipeID}: expected {calories}, actual {newcalories}");
            TestContext.Out.WriteLine($"Calories for recipe {recipeID} is now {newcalories}");
        }


        [Test]
        public void DeleteRecipe()
        {
            DataTable dt = SQLUtility.GetDataTable("select top 1 RecipeID, RecipeName from recipe WHERE (PublishedDate IS NULL AND ArchivedDate IS NULL" +
                " AND DraftDate < DATEADD(DAY, -30, GETDATE())) OR ArchivedDate < DATEADD(DAY, -30, GETDATE())");
            int recipeID = 0;            
            if (dt.Rows.Count > 0)
            {
                recipeID = (int)dt.Rows[0]["RecipeID"];    
            }
            Assume.That(recipeID > 0, "No recipes in DB, can't run test");
            TestContext.Out.WriteLine("existing recipe with ID " + recipeID);
            TestContext.Out.WriteLine("ensure that app can delete " + recipeID);
            bizRecipe recipe = new();
            recipe.Load(recipeID);
            recipe.Delete();
            DataTable dtdeleted = SQLUtility.GetDataTable("select * from recipe where recipeID = " + recipeID);
            ClassicAssert.IsTrue(dtdeleted.Rows.Count == 0, "record with recipeID " + recipeID + " exists in db");
            TestContext.Out.WriteLine("Record with recipeID " + recipeID + " does not exist in this db");
        }

        [Test]
        public void LoadRecipe()
        {
            int recipeid = GetExistingRecipeID();
            Assume.That(recipeid > 0, "No recipes in DB to test.");
            TestContext.Out.WriteLine("existing recipe with ID " + recipeid);
            TestContext.Out.WriteLine("ensure that app loads recipe " + recipeid);
            bizRecipe recipe = new();
            recipe.Load(recipeid);
            int loadedid = recipe.RecipeID;
            ClassicAssert.IsTrue(loadedid == recipeid, loadedid + "<>" + recipeid);
            TestContext.Out.WriteLine("Loaded recipe(" + loadedid + ") " + recipeid);
        }

        [Test]
        public void GetRecipeList()
        {
            int recipecount = SQLUtility.GetFirstColumnFirstRowValue("select total = count(*) from recipe");
            Assume.That(recipecount > 0, "no recipes in DB, can't test");
            TestContext.Out.WriteLine("num of recipes in DB = " + recipecount);
            TestContext.Out.WriteLine("ensure that num of rows returned by app matches " + recipecount);
            bizRecipe recipe = new();
            var lst = recipe.GetList();
            ClassicAssert.IsTrue(lst.Count == recipecount, "num rows returned by app " + lst.Count + "does not equal " + recipecount);
            TestContext.Out.WriteLine("number of rows in recipe returned by app = " + lst.Count);
        }

        [Test]
        public void SearchRecipe()
        {
            string recipename = "e";
            int recipecount = SQLUtility.GetFirstColumnFirstRowValue($"select total = count(*) from recipe where recipename like '%{recipename}%'");
            TestContext.Out.WriteLine("Num of search results in DB = " + recipecount);
            TestContext.Out.WriteLine("Ensure that num of rows return by app matches " + recipecount);
            bizRecipe recipe = new();
            List<bizRecipe> lst = recipe.Search(recipename);
            ClassicAssert.IsTrue(lst.Count == recipecount, "num rows returned by search (" + lst.Count + ") <> " + recipecount);
            TestContext.Out.WriteLine("Number of rows in search results return by app = " + lst.Count);
        }

        [Test]
        public void GetIngredientList()
        {
            int ingredientcount = SQLUtility.GetFirstColumnFirstRowValue("select total = count(*) from ingredient");
            Assume.That(ingredientcount > 0, "no ingredients in DB, can't test");
            TestContext.Out.WriteLine("num of ingredients in DB = " + ingredientcount);
            TestContext.Out.WriteLine("ensure that num of rows returned by app matches " + ingredientcount);
            bizIngredient ing = new();
            var lst = ing.GetList();
            ClassicAssert.IsTrue(lst.Count == ingredientcount, "num rows returned by app " + lst.Count + "does not equal " + ingredientcount);
            TestContext.Out.WriteLine("number of rows in ingredient returned by app = " + lst.Count);
        }

        [Test]
        public void SearchIngredient()
        {
            string ingredientname = "e";
            int ingredientcount = SQLUtility.GetFirstColumnFirstRowValue($"select total = count(*) from ingredient where ingredientname like '%{ingredientname}%'");
            TestContext.Out.WriteLine("Num of search results in DB = " + ingredientcount);
            TestContext.Out.WriteLine("Ensure that num of rows return by app matches " + ingredientcount);
            bizIngredient ing = new();
            List<bizIngredient> lst = ing.Search(ingredientname);
            ClassicAssert.IsTrue(lst.Count == ingredientcount, "num rows returned by search (" + lst.Count + ") <> " + ingredientcount);
            TestContext.Out.WriteLine("Number of rows in search results return by app = " + lst.Count);
        }

        private int GetExistingRecipeID()
        {
            return SQLUtility.GetFirstColumnFirstRowValue("select top 1 recipeID from recipe");
        }
        [Test]
        public void EditRecipeInvalidCalories()
        {
            int recipeID = GetExistingRecipeID();
            Assume.That(recipeID > 0, "no recipes in db, can't run test");
            int calories = SQLUtility.GetFirstColumnFirstRowValue("select top 1 calories from recipe where recipeID <> " + recipeID);
            int currentcalories = SQLUtility.GetFirstColumnFirstRowValue("select top 1 calories from recipe where recipeID = " + recipeID);
            calories = calories - calories;
            TestContext.Out.WriteLine("change recipeID " + recipeID + " calories from " + currentcalories + " to " + calories);                     
            DataTable dt = Recipe.Load(recipeID);

            dt.Rows[0]["calories"] = calories;
            Exception ex = ClassicAssert.Throws<Exception>(() => Recipe.Save(dt))!;
            TestContext.Out.WriteLine(ex.Message);
            
        }

        [Test]
        public void EditRecipeInvalidRecipeName()
        {
            int recipeID = GetExistingRecipeID();
            Assume.That(recipeID > 0, "no recipes in db, can't run test");
            string recipename = SQLUtility.GetDataTable("select top 1 recipename from recipe where recipeID <> " + recipeID).Rows[0][0].ToString()!;
            string currentrecipename = SQLUtility.GetDataTable("select top 1 recipename from recipe where recipeID = " + recipeID).Rows[0][0].ToString()!;
            TestContext.Out.WriteLine("change recipeID " + recipeID + " recipename from " + currentrecipename + " to " + recipename);
            DataTable dt = Recipe.Load(recipeID);
            dt.Rows[0]["recipename"] = recipename;

            Exception ex = ClassicAssert.Throws<Exception>(() => Recipe.Save(dt))!;
            TestContext.Out.WriteLine(ex.Message);
        }

        [Test]
        public void EditRecipeInvalidDraftDate()
        {
            int recipID = GetExistingRecipeID();
            Assume.That(recipID > 0, "no recipes in db, can't run test");

            DataTable dt = Recipe.Load(recipID);

            DateTime currentdraftdate = (DateTime)dt.Rows[0]["draftdate"];
            DateTime draftdate = new DateTime(2000, 1, 1);

            TestContext.Out.WriteLine("change recipeID " + recipID + " draftdate from " + currentdraftdate + " to " + draftdate);
            dt.Rows[0]["draftdate"] = draftdate;

            Exception ex = ClassicAssert.Throws<Exception>(() => Recipe.Save(dt))!;
            TestContext.Out.WriteLine(ex.Message);
        }
        [Test]
        public void EditRecipeInvalidCuisineID()
        {
            int recipID = GetExistingRecipeID();
            Assume.That(recipID > 0, "no recipes in DB, can't run test");

            DataTable dt = Recipe.Load(recipID);
            int cuisineID = SQLUtility.GetFirstColumnFirstRowValue("select max (cuisineID) + 1 from Cuisine");

            TestContext.Out.WriteLine("change reicpeID " + recipID + " cuisineID to invalid ID " + cuisineID);

            dt.Rows[0]["cuisineID"] = cuisineID;

            Exception ex = ClassicAssert.Throws<Exception> (() => Recipe.Save(dt))!;
            TestContext.Out.WriteLine (ex.Message);
        }

        [Test]
        public void DeleteRecipeWithRelatedRecord()
        {
            DataTable dt = SQLUtility.GetDataTable("select top 1 r.recipeID, r.RecipeName from recipe r left join Recipe cbr on r.recipeID = cbr.recipeID where cbr.recipeID is not null"
                );
            int recipeID = 0;
            string recipedesc = "";
            if (dt.Rows.Count > 0)
            {
                recipeID = (int)dt.Rows[0]["recipeID"];
                recipedesc = (string)dt.Rows[0]["RecipeName"];
            }
            Assume.That(recipeID > 0, "no recipes in Cookbooks found in DB, can't run test");
            TestContext.Out.WriteLine("existing recipe in Cookbook with ID = " + recipeID + " " + recipedesc);
            TestContext.Out.WriteLine("ensure that app cannot delete " + recipeID);
            Exception ex = ClassicAssert.Throws<Exception>(() => Recipe.Delete(dt))!;
            TestContext.Out.Write(ex.Message);
        }

        [Test]
        public void DeletePublishedRecipe()
        {
            string sql = @" select top 1 r.RecipeID, r.RecipeName
                from Recipe r
                where r.PublishedDate is not null
                and
                (
                    r.ArchivedDate is null
                    or r.ArchivedDate >= dateadd(day, -30, getdate())
                )";
            
            DataTable dt = SQLUtility.GetDataTable(sql);
            int recipeID = 0;
            string recipedesc = "";
            if(dt.Rows.Count > 0)
            {
                recipeID = (int)dt.Rows[0]["recipeid"];
                recipedesc = (string)dt.Rows[0]["RecipeName"];                
            }
            Assume.That(recipeID > 0, "no recipes that are drafted or archived for 30 days, can't run test");
            TestContext.Out.WriteLine("existing recipe with draft/archived date that doesn't allow deletes with ID = " + recipeID + " " + recipedesc);
            TestContext.Out.WriteLine("ensure that app cannot delete " + recipeID);
            Exception ex = ClassicAssert.Throws<Exception>(() => Recipe.Delete(dt))!;
            TestContext.Out.WriteLine(ex.Message);
        }
    }
}
