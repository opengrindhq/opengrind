class Solution {
    public long countDistinctPermutations(String s) {
        int n = s.length();
        Map<Character, Integer> counts = new HashMap<>();
        for (char c : s.toCharArray()) counts.merge(c, 1, Integer::sum);
        long result = 1;
        for (int i = 2; i <= n; i++) result *= i;
        for (int k : counts.values()) {
            long repeats = 1;  // the ways the k copies of this letter can trade places
            for (int i = 2; i <= k; i++) repeats *= i;
            result /= repeats;
        }
        return result;
    }
}
