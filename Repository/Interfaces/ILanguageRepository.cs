using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Models.Entity;

namespace TechHub.Repository.Interfaces
{
    public interface ILanguageRepository
    {
        List<Language> GetLanguages();
        public void AddToDb(Language language);
        bool CheckLanguage(string name);
        int GenerateId();
    }
}