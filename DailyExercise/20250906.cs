namespace DailyExercise;

internal class _20250906
{
    void Run()
    {
        int x = 10;
        int z = 100;

        for (int i = 0; i < 10; i++)
        {
            x += i;
            z += x;
        }
        Console.Write(z);
        Console.Write(' ');


    }

    class Implicit
    {
        public static implicit operator Implicit(in int x) => new();

        public static explicit operator int(in Implicit z) => 1;
    }
}
