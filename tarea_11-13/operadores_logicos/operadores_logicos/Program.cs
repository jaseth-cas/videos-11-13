// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

//tipos de operadores lógicos: &&, ||, !, ^

bool valor1 = true;
bool valor2 = false;
bool valor3 = true;

/*el valor && funciona para comparar dos valores o mas y funciona al 
cumplirse todas las condiciones*/
bool res = valor1 && valor2;

Console.WriteLine(res);

/*el valor || funciona para comparar dos valores o mas y funciona al 
cumplirse una u otra condición*/
bool res1 = valor1 || valor2;

Console.WriteLine(res1);

bool res2 = (valor1 && valor2) || valor3;
Console.WriteLine(res2);

// el valor not funciona poniendo la respuesta al reves
bool res3 = !valor1;
Console.WriteLine(res3);

//funciona al consultar si los argumentos son diferentes
bool res4 = valor1 ^ valor2;
Console.WriteLine(res4);