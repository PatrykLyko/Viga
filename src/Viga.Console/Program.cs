using System.Linq.Expressions;
using Viga.Core.Entities;

Player p1 = new Player("Piotr");
Player p2 = new Player("Jurek");

Team t1 = new Team("Boys");
t1.AddPlayer(p1);
t1.AddPlayer(p2);

System.Console.WriteLine(t1);
