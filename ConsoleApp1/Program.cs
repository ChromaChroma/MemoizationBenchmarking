// See https://aka.ms/new-console-template for more information


using System.Numerics;
using System.Xml;

//DIAMOND
// for(int j=0;j<9;j++){
// string h(int i){
// string x=new(' ',10-i);
// var z="";for(int k=1;k<2*i;k++)z+=i-Math.Abs(i-k);
// var y=x+z+x+"\n";
// return i<=j?y+h(i+1)+y:y;
// }}


//COLLATZ
// for(int i=1;i<1001;i++){ 
// int h(int j)=>j==1?0:1+h(j%2==0?j/2:j*3+1);
// Console.WriteLine(h(i));
// }



// for(int j=3;j<9;j++){
//     string h(int i){
//         string x=new(' ',j-i);
//         var z="";for(int k=1;k<2*j;k++)z+='*';
//         var y=x+z+x+"\n";
//         return i<=j?y+h(i+1):y;
//     }
//
//     Console.WriteLine(h(1));
// }




// var r = BigInteger.One;
// new BigInteger(1);
// new BigInteger("10000");



// for (int i = -1; i < 2; i++)
// {
//     for (int j = -1; j < 2; j++)
//     {
//     
//     }
// }
// (int x,int y)D(char c)=>c switch {'↙'or'↲'or'⇙'=>(-1,-1),'←'or'⇐'or'⇦'=>(-1,0),'↖'or'↰'or'⇖'=>(-1,1),'↓'or'⇓'or'⇩'=>(0,-1),'↔'or'↕'or'⇔'or'⇕'or'⥀'or'⥁'=>(0,0),'↑'or'⇑'or'⇧'=>(0,1),'↘'or'↳'or'⇘'=>(1,-1),'→'or'⇒'or'⇨'=>(1,0),'↗'or'↱'or'⇗'=>(1,1),_ => (0,0)};
// // string a="↙←↖↓↔↑↘→↗",b="-1,-1 -1,0 -1,1 0,-1 0,0 0,1 1,-1 1,0 1,1";
// // (int x,int y) D(char c){
// //     int i=a.IndexOf(c);
// //     if(i<0) return (0,0);
// //     var s=b.Split(' ')[i].Split(',');
// //     return (int.Parse(s[0]),int.Parse(s[1]));
// // }
// Dictionary<char, int[]> d = new()
// {
//     { '↙', [-1, -1] }, { '↲', [-1, -1] }, { '⇙', [-1, -1] },
//     { '←', [-1,  0] }, { '⇐', [-1,  0] }, { '⇦', [-1,  0] },
//     { '↖', [-1,  1] }, { '↰', [-1,  1] }, { '⇖', [-1,  1] },
//     { '↓', [ 0, -1] }, { '⇓', [ 0, -1] }, { '⇩', [ 0, -1] },
//     { '↔', [ 0,  0] }, { '↕', [ 0,  0] }, { '⇔', [ 0,  0] },
//     { '⇕', [ 0,  0] }, { '⥀', [ 0,  0] }, { '⥁', [ 0,  0] },
//     { '↑', [ 0,  1] }, { '⇑', [ 0,  1] }, { '⇧', [ 0,  1] },
//     { '↘', [ 1, -1] }, { '↳', [ 1, -1] }, { '⇘', [ 1, -1] },
//     { '→', [ 1,  0] }, { '⇒', [ 1,  0] }, { '⇨', [ 1,  0] },
//     { '↗', [ 1,  1] }, { '↱', [ 1,  1] }, { '⇗', [ 1,  1] }
//
// };
// Console.WriteLine(d['←'][0]);
// int[] r = [0,0];
// var m = (0, 0);
// foreach (var a in args)
// {
//     var (x, y)=D(a[0]);
//     r[0]+=x;r[1]+=y;
// }
// string f (int x) => x <1 ? "" : f(x - 1) + "\n" + string.Concat(Enumerable.Range(1, x).Concat(Enumerable.Range(1, x - 1).Reverse())) + "\n" + f(x - 1);
// Func<int, string> f;
// f = (int x) => f(x - 1) + string.Concat(Enumerable.Range(1, x).Concat(Enumerable.Range(1, x - 1).Reverse())) +
//                f(x - 1) + "\n";

// Console.Write(f(3));
// Console.WriteLine( string.Concat(Enumerable.Range(1, 3).Concat(Enumerable.Range(1, 3 - 1).Reverse())));

// string g (int i) {
//     var x=new string(' ', 9 - i);
//     var y = x + string.Concat(Enumerable.Range(1, i).Concat(Enumerable.Range(1, i - 1).Reverse())) + x + "\n";
//     return i>8?y:y+g(i + 1)+y;
// }
// for(int i=1;i<10;i++)Console.Write(g(i));
// Console.Write(g(3));

// Console.WriteLine(h(1));
// }



// int d = 4;
// var z = string.Concat(Enumerable.Range(1, 2*d-1).Select(k => $"{d - Math.Abs(d-k)}"));
// Console.WriteLine(z);
// var z=string.Concat(Enumerable.Range(1,i).Select(k=>$"{i-Math.Abs(i-k)}"));
// var r = "";
// for (int i = 1; i < 10; i++)
// {
//     var x = new string(' ', 9 - i);
//     var y = x + i + x;
//     r = y
// }

//
// using System.Text.Json;
//   
// // string json = "true"; // <- note: it's literally 'true', not { "something": true }
// // bool obj = JsonSerializer.Deserialize<bool>(json);
// // Console.WriteLine(obj);
// //
// // string Do(object x)
// // {
// //     
// //     return JsonSerializer.Serialize(x, x?.GetType() ?? typeof(object));
// // } 
// //
// // var  z = Do(1);
// // var  z1 = Do(true);
// // var  z2 = Do(new object());
// // Console.WriteLine("s");
//
// IEnumerable<string> xs = new string[] {"1", "2", "3"};
// var type = xs.GetType();
//
// var isIEnumerable =
//     // typeof(IEnumerable).IsAssignableFrom(type) ||
//     type.GetInterfaces().Any(i =>
//         i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>));
// Console.WriteLine(isIEnumerable);
// // Console.WriteLine(typeof(xs).IsInterface);
//
// // Console.WriteLine(JsonSerializer.Serialize(xs));
// Console.WriteLine(xs.GetType().ToString());
//
// JsonSerializer.Deserialize<IEnumerable<string>[]>(JsonSerializer.Serialize(xs));