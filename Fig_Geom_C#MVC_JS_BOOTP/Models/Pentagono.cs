namespace Fig_Geom_C_MVC_JS_BOOTP.Models
{
    class Pentagono : FiguraConLati
    {
        public Pentagono() : base("Pentagono")
        {
            _lati = new double[1];
        }

        public Pentagono(double lato) : base("Pentagono")
        {
            _lati = new double[1] { lato };
        }

        public override double CalcoloPerimetro()
        {
            return _lati[0] * 5;
        }

        public override double CalcoloArea()
        {
            // Giusto per vedere un'altra modalità utilizzando
            // l’indicizzatore dall’interno della classe in cui risiede
            // (in questo caso è ereditato).
            return (Math.Pow(this[0], 2) * 1.72);

        }
    }
}
