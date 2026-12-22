namespace ZeroDrop.Core;

/// <summary>Interface strings. en is the source language; every key must exist in all of them.</summary>
public static class Text
{
    public static readonly string[] Languages = ["en", "pt", "fr"];

    public static string Detect(string? browserLanguage)
    {
        var two = (browserLanguage ?? "").ToLowerInvariant().Split('-')[0];
        return Languages.Contains(two) ? two : "en";
    }

    public static string Get(string language, string key) =>
        All.TryGetValue(key, out var row) ? row[Math.Max(0, Array.IndexOf(Languages, language))] : key;

    public static readonly IReadOnlyDictionary<string, string[]> All = new Dictionary<string, string[]>
    {
        ["tagline"] = ["Find the leaks in your subscriptions", "Ache os vazamentos das suas assinaturas", "Trouvez les fuites de vos abonnements"],
        ["monthly"] = ["Per month", "Por mês", "Par mois"],
        ["leak"] = ["Leak per year", "Vazamento por ano", "Fuite par an"],
        ["name"] = ["Name", "Nome", "Nom"],
        ["price"] = ["Price", "Preço", "Prix"],
        ["previous"] = ["Old price (optional)", "Preço antigo (opcional)", "Ancien prix (facultatif)"],
        ["cycle"] = ["Billing cycle", "Ciclo de cobrança", "Cycle de facturation"],
        ["weekly"] = ["Weekly", "Semanal", "Hebdomadaire"],
        ["monthlyCycle"] = ["Monthly", "Mensal", "Mensuel"],
        ["quarterly"] = ["Quarterly", "Trimestral", "Trimestriel"],
        ["yearly"] = ["Yearly", "Anual", "Annuel"],
        ["date"] = ["Next charge", "Próxima cobrança", "Prochain prélèvement"],
        ["trial"] = ["Free trial", "Teste grátis", "Essai gratuit"],
        ["inUse"] = ["I still use it", "Ainda uso", "Je l’utilise encore"],
        ["add"] = ["Add", "Adicionar", "Ajouter"],
        ["remove"] = ["Remove", "Remover", "Supprimer"],
        ["currency"] = ["Currency", "Moeda", "Devise"],
        ["language"] = ["Language", "Idioma", "Langue"],
        ["alerts"] = ["Alerts", "Alertas", "Alertes"],
        ["list"] = ["Subscriptions", "Assinaturas", "Abonnements"],
        ["empty"] = ["Nothing here yet.", "Nada por aqui ainda.", "Rien pour le moment."],
        ["invalid"] = ["Check the name, price and date.", "Confira nome, preço e data.", "Vérifiez le nom, le prix et la date."],
        ["badFile"] = ["This file is not a ZeroDrop backup.", "Este arquivo não é um backup do ZeroDrop.", "Ce fichier n’est pas une sauvegarde ZeroDrop."],
        ["storage"] = ["This browser is not saving data. Export a backup.", "Este navegador não está salvando. Exporte um backup.", "Ce navigateur n’enregistre pas. Exportez une sauvegarde."],
        ["TrialEnding"] = ["Trial ends in {0} day(s)", "Teste acaba em {0} dia(s)", "L’essai se termine dans {0} jour(s)"],
        ["PriceRaised"] = ["Price went up", "O preço subiu", "Le prix a augmenté"],
        ["Unused"] = ["You are not using it", "Você não está usando", "Vous ne l’utilisez pas"],
        ["DueSoon"] = ["Charge in {0} day(s)", "Cobrança em {0} dia(s)", "Prélèvement dans {0} jour(s)"],
        ["perYear"] = ["per year", "por ano", "par an"],
        ["exportCsv"] = ["Export CSV", "Exportar CSV", "Exporter en CSV"],
        ["backup"] = ["Backup (JSON)", "Backup (JSON)", "Sauvegarde (JSON)"],
        ["restore"] = ["Restore backup", "Restaurar backup", "Restaurer"],
        ["privacy"] = ["Your data stays on this device. No account.", "Seus dados ficam neste aparelho. Sem conta.", "Vos données restent sur cet appareil. Sans compte."],
    };
}
