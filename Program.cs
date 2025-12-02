using AoCCS.DayOne;

static void Main(string[] args)
{
    DayOne dayOne = new DayOne();

    string[] readText = File.ReadAllLines("C:\\Users\\arnaud\\source\\repos\\AoCCS\\key0.txt");

    int length = readText.Length;
    (int, int) current = (50, 0);

    int count = 0;
    (bool, int) ankle = (false, 0);

    for (int i = 0; i < length; i++)
    {
        ankle = dayOne.FindAngle(readText[i]);

        if (!ankle.Item1)
        {
            // +/R
            current = dayOne.Wrap(current.Item1, ankle.Item2);
        }
        else
        {
            // -/L
            current = dayOne.Wrap(current.Item1, -ankle.Item2);
        }
        if (current.Item1 == 0)
        {
            //Console.Write("aled\t");
            //count++;
            current.Item2++;
        }
        //else
        //{
        //    //Console.Write("\t");
        //}
        count += current.Item2;

        //Console.WriteLine("current: " + current.Item1 + "\t" + current.Item2 + "\tAnkle: " + ankle.Item1 + "\t" + ankle.Item2 + "\t"+ count);
        //Console.WriteLine(count + "\t" + current.Item2);
        //count += -1*current.Item2;
    }
    Console.WriteLine("Count: " + count);
}
Main(args);
