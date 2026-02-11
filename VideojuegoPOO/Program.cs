
using System;

namespace VideojuegoPOO
{
    
    class Personaje
    {
        protected string nombre;
        protected int vida;
        protected int ataque;
        protected string tipo;
        protected int defensa;   
        protected int velocidad; 

        public Personaje(string nombre, int vida, int ataque, string tipo, int defensa, int velocidad)
        {
            this.nombre = nombre;
            this.vida = vida;
            this.ataque = ataque;
            this.tipo = tipo;
            this.defensa = defensa;
            this.velocidad = velocidad;
        }
        
        public virtual void Atacar()
        {
            Console.WriteLine(nombre + " ataca con fuerza básica de " + ataque);
        }

        public void MostrarInfo()
        {
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Vida: " + vida);
            Console.WriteLine("Ataque: " + ataque);
            Console.WriteLine("Defensa: " + defensa);
            Console.WriteLine("Velocidad: " + velocidad);
            Console.WriteLine("Tipo: " + tipo);
            Console.WriteLine("-------------------------");
        }
    }

    class Guerrero : Personaje
    {
        public Guerrero(string nombre, int vida, int ataque, string tipo, int defensa, int velocidad)
            : base(nombre, vida, ataque, tipo, defensa, velocidad)
        {
        }

       
        public override void Atacar()
        {
            Console.WriteLine(nombre + " ataca con su espada causando " + ataque + " de daño.");
        }
    }

    class Mago : Personaje
    {
        public Mago(string nombre, int vida, int ataque, string tipo, int defensa, int velocidad)
            : base(nombre, vida, ataque, tipo, defensa, velocidad)
        {
        }

        public override void Atacar()
        {
            Console.WriteLine(nombre + " lanza un hechizo causando " + ataque + " de daño.");
        }
    }
   
    class Arquero : Personaje
    {
        public Arquero(string nombre, int vida, int ataque, string tipo, int defensa, int velocidad)
            : base(nombre, vida, ataque, tipo, defensa, velocidad)
        {
        }

       
        public override void Atacar()
        {
            Console.WriteLine(nombre + " dispara una flecha causando " + ataque + " de daño.");
        }
    }
    
    class Orco : Personaje
    {
        public Orco(string nombre, int vida, int ataque, string tipo, int defensa, int velocidad)
            : base(nombre, vida, ataque, tipo, defensa, velocidad)
        {
        }

        public override void Atacar()
        {
            Console.WriteLine(nombre + " golpea brutalmente causando " + ataque + " de daño.");
        }
    }
    
    class Program
    {
        static void Main(string[] args)
        {
           
            Guerrero g1 = new Guerrero("Ronald", 120, 25, "Aliado", 20, 10);
            Mago m1 = new Mago("Merlín", 80, 35, "Aliado", 10, 15);
            Arquero a1 = new Arquero("Legolas", 90, 28, "Aliado", 15, 25);
            Orco o1 = new Orco("Grom", 150, 30, "Villano", 25, 8);

            g1.MostrarInfo();
            m1.MostrarInfo();
            a1.MostrarInfo();
            o1.MostrarInfo();

            g1.Atacar();
            m1.Atacar();
            a1.Atacar();
            o1.Atacar();

            Console.ReadLine();
        }
    }
}

