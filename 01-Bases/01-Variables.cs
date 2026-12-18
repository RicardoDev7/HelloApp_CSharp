partial class Program
{
    static void Variables()
    {
        //Variables númericas
        int age = 32;

        //Variables de texto
        string name = "Ricardo";
        string isStudentText;

        //Variables booleanas
        bool isStudent = true;

        isStudentText = isStudent ? "es" : "no es";

        Console.WriteLine($"El nombre es {name}. Su edad es {age} años y {isStudentText} estudiante");
    }
}