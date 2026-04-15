namespace Fig_Geom_C_MVC_JS_BOOTP.Models
{
    interface IFiguraPiana
    {
        double this[int i] { get; set; }
        int NDati { get; }
        /// <summary>
        /// Qui non è inseribile private, ad esempio, per set,
        /// la scelta spetta all'implementazione.
        /// Dalla versione 8 del C# invece è possibile.
        /// </summary>
        string Nome { get; }
        double CalcoloPerimetro();

        double CalcoloArea();
    }
}
