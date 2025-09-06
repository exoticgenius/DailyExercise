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

        Console.WriteLine("test string");

        FROM from = new FROM();
        from.Prop1 = 1;
        from.Prop2 = "some string into prop 2 at from";
        from.PropGuidGuidGuidGuid= Guid.NewGuid();
        from.Prop3 = 123.13m;
        from.PropFrom = new FROM();

        TO to = new TO();
        to.Prop1 = from.Prop1;
        to.Prop2 = from.Prop2;
        to.PropGuidGuiGuidGuid = from.PropGuidGuidGuidGuid;
        to.Prop3 = from.Prop3;
        to.PropTo = new TO();
    }

    class Implicit
    {
        public static implicit operator Implicit(in int x) => new();

        public static explicit operator int(in Implicit z) => 1;
    }

    class FROM
    {
        public int Prop1 { get; set; }
        public string Prop2 { get; set; }
        public Guid PropGuidGuidGuidGuid { get; set; }
        public decimal Prop3 { get; set; }
        public FROM PropFrom { get; set; }

    }

    class TO
    {
        public int Prop1 { get; set; }
        public string Prop2 { get; set; }
        public Guid PropGuidGuiGuidGuid { get; set; }
        public decimal Prop3 { get; set; }
        public TO PropTo { get; set; }

}
