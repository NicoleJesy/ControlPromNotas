namespace ControlPromNotas
{
    public class Promedio
    {
        public string alumno { get; internal set; }
        
        
            public string Alumno;
            public int Nota1;
            public int Nota2;
            public int Nota3;
            public int Nota4;

            public int MasBaja()
            {
                int menor = int.MaxValue;
                if (Nota1 < Nota2) menor = Nota1; else menor = Nota2;
                if (Nota3 < menor) menor = Nota3;
                if (Nota4 < menor) menor = Nota4;
                return menor;
            }
        public double calculaPromedio()
        {
            return (Nota1 + Nota2 + Nota3 + Nota4 - MasBaja()) / 3.0;
        }
        public string asignacionCondicion()
        {
            double Promedio = calculaPromedio();
            if (Promedio <= 10)
                return "DESAPROBADO";
            else if (Promedio <= 10 && Promedio <= 12.5)
                return "RECUPERACIONE";
            else
                return "APROVADO";

        }

    }

}