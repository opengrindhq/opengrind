class Solution {
    public int makeStringGood(String s) {
        int n = s.length();
        int[] counts = new int[26];
        for (int i = 0; i < n; i++) counts[s.charAt(i) - 'a']++;
        int inf = 2 * n + 2;
        int best = inf;
        for (int f = 1; f <= n; f++) {
            // Cheapest cost so far with the last letter cleared or kept at f.
            int clearCost = 0, keepCost = inf, prev = 0;
            for (int i = 0; i < 26; i++) {
                int count = counts[i];
                int newClear = Math.min(clearCost, keepCost) + count;
                int fromClear = clearCost + Math.abs(count - f + Math.min(prev, Math.max(0, f - count)));
                int fromKeep = keepCost + Math.abs(count - f + Math.min(Math.max(0, prev - f), Math.max(0, f - count)));
                clearCost = newClear;
                keepCost = Math.min(fromClear, fromKeep);
                prev = count;
            }
            best = Math.min(best, Math.min(clearCost, keepCost));
        }
        return best;
    }
}
