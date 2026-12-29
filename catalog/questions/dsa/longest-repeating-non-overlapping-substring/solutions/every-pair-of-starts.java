class Solution {
    public String longestRepeatApart(String s) {
        int n = s.length();
        int bestLen = 0, bestStart = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int gap = j - i;
                int k = 0;
                // Stop at the gap: one more letter and the first copy would run into the second.
                while (k < gap && j + k < n && s.charAt(i + k) == s.charAt(j + k)) k++;
                if (k > bestLen) {
                    bestLen = k;
                    bestStart = i;
                }
            }
        }
        return bestLen > 0 ? s.substring(bestStart, bestStart + bestLen) : "-1";
    }
}
