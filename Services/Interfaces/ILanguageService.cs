using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Models.Entity;

namespace TechHub.Services.Interfaces
{
    public interface ILanguageService
    {
        List<Language> GetLanguages();
        Language? CreateLanguage(string name);
    }
}