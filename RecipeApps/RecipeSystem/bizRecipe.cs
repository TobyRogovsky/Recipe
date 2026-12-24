using CPUFramework;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace RecipeSystem
{
    public class bizRecipe : bizObject <bizRecipe>
    {
        public bizRecipe()
        {

        }
        private int _recipeid;
        private int _userid;
        private int _cuisineid;
        private string _recipename = "";
        private int _calories;
        private DateTime _draftdate;
        private DateTime? _publisheddate;
        private DateTime? _archiveddate;

        public List<bizRecipe> Search(string recipenameval)
        {
            SqlCommand cmd = SQLUtility.GetSQLCommand(this.GetSprocName);
            SQLUtility.SetParamValue(cmd, "RecipeName", recipenameval);
            DataTable dt = SQLUtility.GetDT(cmd);
            return this.GetListFromDataTable(dt);
        }

        public int RecipeID
        {
            get { return _recipeid; }
            set
            {
                if (_recipeid != value)
                {
                    _recipeid = value;
                    InvokePropertyChanged();
                }
            }
        }

        public int UserID
        {
            get { return _userid; }
            set
            {
                if (_userid != value)
                {
                    _userid = value;
                    InvokePropertyChanged();
                }
            }
        }

        public int CuisineID
        {
            get { return _cuisineid; }
            set
            {
                if (_cuisineid != value)
                {
                    _cuisineid = value;
                    InvokePropertyChanged();
                }
            }
        }

        public string RecipeName
        {
            get { return _recipename; }
            set
            {
                if (_recipename != value)
                {
                    _recipename = value;
                    InvokePropertyChanged();
                }
            }
        }

        public int Calories
        {
            get { return _calories; }
            set
            {
                if (_calories != value)
                {
                    _calories = value;
                    InvokePropertyChanged();
                }
            }
        }

        public DateTime DraftDate
        {
            get { return _draftdate; }
            set
            {
                if (_draftdate != value)
                {
                    _draftdate = value;
                    InvokePropertyChanged();
                }
            }
        }

        public DateTime? PublishedDate
        {
            get { return _publisheddate; }
            set
            {
                if (_publisheddate != value)
                {
                    _publisheddate = value;
                    InvokePropertyChanged();
                }
            }
        }

        public DateTime? ArchivedDate
        {
            get { return _archiveddate; }
            set
            {
                if (_archiveddate != value)
                {
                    _archiveddate = value;
                    InvokePropertyChanged();
                }
            }
        }
    }
}
