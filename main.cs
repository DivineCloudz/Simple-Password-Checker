using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        string password = "ILoveKhushi";
        int attempts = 3;
        
        while (true){
            
            Console.Write("Enter your password: ");
            string guess = Console.ReadLine();
            
            if (guess == password){
                
                Console.WriteLine($"{guess} is the correct password\nAccess granted");
                break;
                
            }
            
            else {
                
                Console.WriteLine($"{guess} is the incorrect password\nYou have {attempts} attempts left");
                
                if (attempts == 0){
                    
                    Console.WriteLine("You son of a Bit*h, trying to hack");
                    break;
                    
                }
                
                attempts--;
            }
            
        }
    }
}
