using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Context;
using TechHub.Models.Entity;
using TechHub.Repository.Implementation;
using TechHub.Repository.Interfaces;
using TechHub.Services.Interfaces;

namespace TechHub.Services.Implementation
{
    public class LanguageService : ILanguageService
    {
        ILanguageRepository languageRepository = new LanguageRepository();

        public Language? CreateLanguage(string name)
        {
            var languageExist = languageRepository.CheckLanguage(name);
            if (languageExist)
            {
                return null;
            }
            var langId = languageRepository.GenerateId();
            Language language = new Language(langId, name);
            languageRepository.AddToDb(language);
            return language;
        }

        public List<Language> GetLanguages()
        {
            return languageRepository.GetLanguages();
        }
    }
}