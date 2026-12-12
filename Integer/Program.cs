// See https://aka.ms/new-console-template for more information
// integer 1 
/*
int l=500;
int metr=l/100;
Console.WriteLine($"Metr= {metr}");

//integer 2 
int.TryParse(Console.ReadLine(),out int m);

Console.WriteLine($"resultat{m/1000}");

//integer 3
int.TryParse(Console.ReadLine(), out int bayt);
Console.WriteLine($"Kiloboyat={bayt/1024}");
 
 // integer 4
 int.TryParse(Console.ReadLine(), out int a);
 int.TryParse(Console.ReadLine(), out int b);
Console.WriteLine(a/b);

//integer 5
int.TryParse(Console.ReadLine(), out int a);
int.TryParse(Console.ReadLine(), out int b);
Console.WriteLine(a%b);

  //integer 6
  int.TryParse(Console.ReadLine(), out int a);
  int b = a / 10;
int c = a % 10;
Console.WriteLine($" a{b} b={ c}");

 
  //integer 7
  int.TryParse(Console.ReadLine(), out int a);
  int b = a / 10;
  int c = a % 10;
int summa=b+c;
int zarb = b * c;
Console.WriteLine($"summa ={summa}  zarb ={zarb}" );
 
 //integer 8
 int.TryParse(Console.ReadLine(), out int a);
 int b = a / 10;
 int c = a % 10;
 
 int summa=c*10+b;
 Console.WriteLine($"summa ={summa}  " );

 //integer 9
 int.TryParse(Console.ReadLine(), out int a);
 Console.WriteLine($"summa ={a/100}  " );
  
  //integer 10
 
  Console.WriteLine($"summa ={a/100}  " );
  Console.WriteLine($"summa ={(a/10)%10}  " );

// integer 11
int.TryParse(Console.ReadLine(), out int a);
int s =a/100;
int j = a / 10;
int su =a/10 %10;
Console.WriteLine(s+su+j);

// integer 12
int.TryParse(Console.ReadLine(), out int a);
int su =a %10;
Console.WriteLine(su);

// integer 13
int.TryParse(Console.ReadLine(), out int a);
int k = a % 100 * 10;
int v = a / 100;
Console.WriteLine(k+v);

// integer 14
int.TryParse(Console.ReadLine(), out int a);
int d2 = a / 100;
int d1 = a % 100 / 10;
int d = a % 10;
Console.WriteLine(d*100+d2*10+d1);
*/
//integer 15
int.TryParse(Console.ReadLine(), out int a);
int aa=a/100;
int b=(a-aa*100)/10;
int c = a% 10;
int y = b * 100 + aa * 10 + c;
Console.WriteLine(y);
