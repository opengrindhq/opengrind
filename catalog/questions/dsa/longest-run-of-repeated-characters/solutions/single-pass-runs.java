class Solution {
    public String longestRun(String text) {
        int n = text.length();
        int bestStart = 0, bestLen = 1, start = 0;
        for (int i = 1; i <= n; i++) {
            if (i == n || text.charAt(i) != text.charAt(start)) {
                int length = i - start;
                if (length >= bestLen) {
                    bestStart = start;
                    bestLen = length;
                }
                start = i;
            }
        }
        return text.substring(bestStart, bestStart + bestLen);
    }
}
