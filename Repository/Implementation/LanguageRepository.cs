using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Context;
using TechHub.Models.Entity;
using TechHub.Repository.Interfaces;

namespace TechHub.Repository.Implementation
{
    public class LanguageRepository : ILanguageRepository
    {
        public void AddToDb(Language language)
        {
            TechHubContext.languages.Add(language);
        }

        public bool CheckLanguage(string name)
        {
            foreach (var language in TechHubContext.languages)
            {
                if (language.Name == name)
                {
                    return true;
                }
            }
            return false;
        }

        public int GenerateId()
        {
            return TechHubContext.languages.Count + 1;
        }

        public List<Language> GetLanguages()
        {
            return TechHubContext.languages;
        }
    }
}