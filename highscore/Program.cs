Console.WriteLine("skriv tre namn");

string name = "";
string name1 = "";
string name2 = "";

name = Console.ReadLine(); 
name1 = Console.ReadLine();
name2 = Console.ReadLine();

Console.WriteLine("skriv en siffra för higscore");


string score = ""; 
string score1 = "";
string score2 = "";

score = Console.ReadLine();  
score1 = Console.ReadLine();  
score2 = Console.ReadLine();

int scores = int.Parse(score);
int scores1 = int.Parse(score1);
int scores2 = int.Parse(score2);

List<string> Highscoresname = [];
List<int> Highscore = [];


Highscoresname.Add($"{name}"); 
Highscoresname.Add($"{name1}");
Highscoresname.Add($"{name2}");

Highscore.Add(scores);
Highscore.Add(scores1);
Highscore.Add(scores2);

for (int i = 0; i < Highscoresname.Count; i++)
{
    Console.WriteLine();
}
for (int i = 0; i < Highscore.Count; i++)
{
    Console.WriteLine();
}

Console.ReadLine(); 