
// Solucion 1: se usa reverse() de linq para invertir la cadena y luego se compara con la original para saber si es palindromo
public class Solution1 {
    public bool IsPalindrome(int x) {
        string x_str = x.ToString();
        //string invertido = new string(x_str.Reverse().ToArray()); // el reverse lo devuelve como un char, luego se convierte a array y finalmente a string
        string invertido = string.Concat(x_str.Reverse()); // string.Concat() sabe unir una secuencia de caracteres.
        return x_str == invertido;
    }
}

// Solucion 2: crear una variable invertida apartir de la original para compararla con la original y saber si es palindromo
public class Solution2 {
    public bool IsPalindrome(int x) {
        string x_str = x.ToString();
        string invertido = "";

        for (int i = x_str.Length - 1; i >= 0; i--)
        {
            invertido += x_str[i];
        }

        return invertido == x_str;
    }
}

// Solucion 3: Comparar el primer caracter con el ultimo, el segundo con el penultimo y asi sucesivamente hasta llegar al centro de la cadena
public class Solution3 {
    public bool IsPalindrome(int x) {
        string x_str = x.ToString();
        
        for (int i = 0; i < x_str.Length / 2; i++)
        {
            if (x_str[i] != x_str[x_str.Length - 1 - i])
            {
                return false;
            }
        }
        
        return true;
    }
}

// Solucion 4: Invertir el número y compararlo con el original
public class Solution4 {
    public bool IsPalindrome(int x) {
        // Los negativos nunca son palíndromos - Los números que terminan en 0 (excepto el 0) tampoco.
        if (x < 0 || (x % 10 == 0 && x != 0))
        {
            return false;
        }

        int original = x;
        int invertido = 0;

        while (x > 0)
        {
            invertido = invertido * 10 + (x % 10);
            x /= 10;
        }
        
        return original == invertido;
    }
}

public class Solution5 {
    public bool IsPalindrome(int x) {
        // Los negativos nunca son palíndromos - Los números que terminan en 0 (excepto el 0) tampoco.
        if (x < 0 || (x % 10 == 0 && x != 0))
        {
            return false;
        }

        int revertido = 0;

        while (x > revertido)
        {
            int ultimoDigito = x % 10;
            revertido = revertido * 10 + ultimoDigito;
            x /= 10;
        }

        // Cantidad par de dígitos
        if (x == revertido)
        {
            return true;
        }

        // Cantidad impar de dígitos
        return x == revertido / 10;
    }
}
