class Solution {
    public String longestPalindrome(String s) {
        int n = s.length(), bestStart = 0, bestLength = 1;
        for (int center = 0; center < n; center++) {
            for (int parity = 0; parity < 2; parity++) {
                int left = center, right = center + parity;
                while (left >= 0 && right < n && s.charAt(left) == s.charAt(right)) {
                    left--;
                    right++;
                }
                int length = right - left - 1;
                if (length > bestLength) {
                    bestStart = left + 1;
                    bestLength = length;
                }
            }
        }
        return s.substring(bestStart, bestStart + bestLength);
    }
}
