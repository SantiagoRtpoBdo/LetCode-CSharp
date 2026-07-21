
// Solucion comun donde se suma dato por dato para dar el target
public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        
        for (int i = 0; i < nums.Length; i++)
        {
            for (int j = i + 1; j < nums.Length; j++)
            {
                if (nums[i] + nums[j] == target)
                {
                    return new int[] { i, j };
                }
            }
        }

        return Array.Empty<int>();
    }
}

// Solucion optima con un diccionario
public class Solution1 {
    public int[] TwoSum(int[] nums, int target) {
        
        Dictionary<int, int> map = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
        {
            int complemento = target - nums[i];

            if (map.ContainsKey(complemento))
            {
                return new int[] { map[complemento], i };
            }

            map[nums[i]] = i;
        }

        return Array.Empty<int>();
    }
}
