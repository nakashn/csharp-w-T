Console.WriteLine("Hello, World!");
Console.WriteLine("Arthematic operator");
int a = 17;

int b = 5;
Console.WriteLine(a + b);
Console.WriteLine(a - b);
Console.WriteLine(a * b);
Console.WriteLine(a / b);
Console.WriteLine(a % b);
Console.WriteLine(17.0 / 5);


Console.WriteLine("Assignment  operators");
int score = 10;
score += 5;
score += 3;
score += 2;
Console.WriteLine(score);

//write a program that prints distnction if marks>80 , pass if marks >40
// and fail if marks >40


int marks = 80 ;

if (marks >= 80){
    Console.WriteLine("Distinction");
}
else if (marks > 40){
    Console.WriteLine("Pass");
}
else{
    Console.WriteLine("Fail");
}

for (int i = 1; i <= 5; i++){
    Console.WriteLine(i);
}
