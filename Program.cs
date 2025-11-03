using Practica2;
string res = Contabilidad.GenerarWord();

string adap = WordToExcel.WordtoExcel(res);

Ventas.RecibeEXCEL(adap);
    