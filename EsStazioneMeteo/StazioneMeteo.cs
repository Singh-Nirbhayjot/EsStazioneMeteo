using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace EsStazioneMeteo
{
    public class StazioneMeteo
    {
        private int numeroStazione;
        private double barometro;
        private double temp00;
        private double temp06;
        private double temp12;
        private double temp18;
        private double pluviometro;
        private double igrometro;
        private double anemometro;
        private int giorno;

        public int NumeroStazione
        {
            get { return numeroStazione; }
            set { numeroStazione = value; }
        }
        public double Barometro
        {
            get { return barometro; }
            set { barometro = value; }
        }
        public double Temp00
        {
            get { return temp00; }
            set { temp00 = value; }
        }
        public double Temp06
        {
            get { return temp06; }
            set { temp06 = value; }
        }
        public double Temp12
        {
            get { return temp12; }
            set { temp12 = value; }
        }
        public double Temp18
        {
            get { return temp18; }
            set { temp18 = value; }
        }
        public double Pluviometro
        {
            get { return pluviometro; }
            set { pluviometro = value; }
        }
        public double Igrometro
        {
            get { return igrometro; }
            set { igrometro = value; }
        }
        public double Anemometro
        {
            get { return anemometro; }
            set { anemometro = value; }
        }
        public int Giorno
        {
            get { return giorno; }
            set { giorno = value; }
        }
        //get //Prendere valore
        // {
        //      return numeroStazione;
        //}
        //set //Dare valore a qualcun'altro 
        //       {
        //         numeroStazione = value;  //Se qualcuno esterno fa stazione.NumeroStazione = 5 allora value qua diventa 5
        //   }
        public StazioneMeteo(int numeroStazione, double barometro, double temp00, double temp06, double temp12, double temp18, double pluviometro, double igrometro, double anemometro, int giorno)
        {
            this.numeroStazione = numeroStazione;
            this.barometro = barometro;
            this.temp00 = temp00;
            this.temp06 = temp06;
            this.temp12 = temp12;
            this.temp18 = temp18;
            this.pluviometro = pluviometro;
            this.igrometro = igrometro;
            this.anemometro = anemometro;
            this.giorno = giorno;
        }
        public bool Piovuto()
        {
            if (pluviometro > 0)
            {
                return true;
            }
            else return false;
        }
        public void Reset()
        {
            barometro = 0;
            temp00 = 0;
            temp06 = 0;
            temp12 = 0;
            temp18 = 0;
            pluviometro = 0;
            igrometro = 0;
            anemometro = 0;
            giorno++;
        }
        public string Dati()
        {
            return $"Stazione {numeroStazione} | Giorno: {giorno} \n" +
                   $"Barometro: {barometro} hPa \n" +
                   $"Temperature: 00:00 = {temp00} °C\n"+
                   $"06:00 = {temp06}°C\n"+ 
                   $"12:00 = {temp12}°C\n" +
                   $"18:00 = {temp18}°C \n" +
                   $"Pioggia: {pluviometro} mm\n " +
                   $"Umidità: {igrometro}% \n" +
                   $"Vento: {anemometro} km/h";
        }
        public string Report()
        {
            string pioggia;
            if (Piovuto())
            {
                 pioggia = "Si, ha piovuto";
            }
            else
            {
                 pioggia = "No, non ha piovuto";
            }
            return $"---REPORT STAZIONE {numeroStazione} | GIORNO: {giorno}----\n" +
                   $"Barometro: {barometro} hPa \n" +
                   $"Temperatura 00:00 = {temp00} °C\n" +
                   $"Temperatura 06:00 = {temp06}°C\n" +
                   $"Temperatura 12:00 = {temp12}°C\n" +
                   $"Temperatura 18:00 = {temp18}°C\n" +
                   $"Pioggia: {pluviometro} mm\n" +
                   $"Umidità: {igrometro}% \n" +
                   $"Vento: {anemometro} km/h\n" +
                   $"Ha piovuto? {pioggia}\n";
            
               
        }
    }
}
