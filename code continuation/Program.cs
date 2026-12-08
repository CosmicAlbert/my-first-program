using System;
using System.Collections.Generic;


namespace code_continuation
{
    class Program
    {
        static void Main(string[] args)
        {


            String name = PlanetRadius.Earth.ToString();
            Console.WriteLine(name);
        }
    }



    enum Planets { 
        Mercury,Venus, Earth, Mars, Jupiter, Saturn, Uranus, Neptune, Pluto
    
    
    }
    enum PlanetRadius {

        Mercury = 2439,
        Venus = 6051, 
        Earth = 6371, 
        Mars = 7623, 
        Jupiter = 27136, 
        Saturn = 2736, 
        Uranus = 3723, 
        Neptune = 327623, 
        Pluto = 2376
    }

}
