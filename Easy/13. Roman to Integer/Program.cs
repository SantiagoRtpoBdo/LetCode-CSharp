
public class Solution { 
    public int RomanToInt(string s) {
        
        Dictionary<char, int> valores = new Dictionary<char, int>()
        {
            {'I', 1},
            {'V', 5},
            {'X', 10},
            {'L', 50},
            {'C', 100},
            {'D', 500},
            {'M', 1000}
        };

        int resultado = 0; 
        int ultimovalor = 0;

        for(int i = s.Length - 1; i >= 0; i--){

            int valorActual = valores[s[i]];

            if(valorActual < ultimovalor)
            {
                resultado -= valorActual;
            }
            else
            {
                resultado += valorActual;
            }

            ultimovalor = valorActual;
        }

        return resultado;
        
    }
}