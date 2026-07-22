
public class Solution {
    public bool IsValid(string s) {
        
        Stack<char> pila = new Stack<char>();

        foreach(char c in s){
            
            if(c == '[' || c == '{' || c == '('){
                pila.Push(c);
            }
            else{

                if(pila.Count == 0){
                    return false;
                }
                
                if (
                    (c == ')' && pila.Peek() != '(') ||
                    (c == ']' && pila.Peek() != '[') ||
                    (c == '}' && pila.Peek() != '{')
                )
                {
                    return false;
                }

                pila.Pop();
            }
        }
        return pila.Count == 0;
    }
}


public class Solution2{
    public bool IsValid(string s)
    {
        Stack<char> pila = new Stack<char>();

        Dictionary<char, char> pares = new Dictionary<char, char>()
        {
            { ')', '(' },
            { ']', '[' },
            { '}', '{' }
        };

        foreach (char c in s)
        {
            if (c == '(' || c == '[' || c == '{')
            {
                pila.Push(c);
            }
            else
            {
                if (pila.Count == 0)
                {
                    return false;
                }

                if (pila.Peek() != pares[c])
                {
                    return false;
                }
                
                pila.Pop();
            }
        }

        return pila.Count == 0;
    }
}