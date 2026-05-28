Console.InputEncoding = System.Text.Encoding.Unicode;
Console.OutputEncoding = System.Text.Encoding.Unicode;

Console.WriteLine("-------Task 1--------");
Console.Write("Введіть рядок: ");
string s = Console.ReadLine();
int pos = s.IndexOf('.');
if (pos != -1)
{
    int count = s.Length - pos - 1;
    Console.WriteLine("Кількість символів після точки: " + count);
}
else    {Console.WriteLine("Точка не знайдена"); }


Console.WriteLine("-------Task 2--------");
Console.Write("Введіть рядок S: ");
string S = Console.ReadLine();

Console.Write("Введіть S1: ");
string S1 = Console.ReadLine();

Console.Write("Введіть S2: ");
string S2 = Console.ReadLine();

int pos1 = S.IndexOf(S1);
if (pos1 != -1)
{
    S = S.Remove(pos1, S1.Length);
    S = S.Insert(pos1, S2);
}
Console.WriteLine("Новий рядок:");
Console.WriteLine(S);


Console.WriteLine("-------Task 3--------");
Console.Write("Введіть речення: ");
string sentence = Console.ReadLine();
string[] words = sentence.Split(' ');
for (int i = 0; i < words.Length; i++)
{
    if (words[i].EndsWith("ing"))    {words[i] = words[i].Substring(0, words[i].Length - 3) + "ed";}
}
string result = string.Join(" ", words);
Console.WriteLine("Нове речення:");
Console.WriteLine(result);

Console.WriteLine("-------Task 4--------");
Console.Write("Введіть речення: ");
string sentence1 = Console.ReadLine();
string[] words1 = sentence1.Split(' ');
Console.WriteLine("Симетричні слова:");
foreach (string word in words1)
{
    char[] arr = word.ToCharArray();
    Array.Reverse(arr);
    string reversed = new string(arr);
    if (word.ToLower() == reversed.ToLower())
    {
        Console.Write(word + " ");
    }
}   