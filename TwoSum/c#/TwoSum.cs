int[] RetornaSuma(int[] arreglo, int target)
{
    for (int i = 0; i < arreglo.Length; i++)
    {
        for (int j = i + 1; j < arreglo.Length; j++)
        {
            if (arreglo[i] + arreglo[j] == target)
                return [i, j];
        }
    }
    return [];
}


var result = RetornaSuma([2, 3, 4, 5], 9);
if (result.Length > 0)
{
    foreach (var i in result)
    {
        System.Console.WriteLine(i);
    }
}
else
{ 
    System.Console.WriteLine("No se cumple la condicion");
}
