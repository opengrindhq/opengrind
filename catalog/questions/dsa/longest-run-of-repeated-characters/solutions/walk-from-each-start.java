class Solution {
    public String longestRun(String text) {
        int n = text.length();
        int bestStart = 0, bestLen = 1;
        for (int start = 0; start < n; start++) {
            int end = start + 1;
            while (end < n && text.charAt(end) == text.charAt(start)) {
                end++;
            }
            int length = end - start;
            if (length >= bestLen) {
                bestStart = start;
                bestLen = length;
            }
        }
        return text.substring(bestStart, bestStart + bestLen);
    }
}
