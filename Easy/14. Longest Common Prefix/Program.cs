// comparacion vertical
public class Solution {
    public string LongestCommonPrefix(string[] strs) {

        string referencia = strs[0];

        for(int i = 0; i < referencia.Length; i++){
            for(int j = 1; j < strs.Length; j++){
                if( i >= strs[j].Length  || referencia[i] != strs[j][i]){
                    return referencia.Substring(0, i);
                }
            }
        }

        return referencia;  
    }
}

// comparacion horizontal

