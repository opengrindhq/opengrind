class Solution {
    // The longest palindrome that letters start to end can make, skipping any. 0 when there are no letters.
    private int longestInside(String s, int start, int end) {
        if (start > end) return 0;
        int n = s.length();
        int[] under = new int[n];
        for (int a = end; a >= start; a--) {
            int[] row = new int[n];
            row[a] = 1;
            for (int b = a + 1; b <= end; b++) {
                if (s.charAt(a) == s.charAt(b)) row[b] = under[b - 1] + 2;
                else row[b] = Math.max(under[b], row[b - 1]);
            }
            under = row;
        }
        return under[end];
    }

    public int longestPalindrome(String word1, String word2) {
        int split = word1.length();
        String s = word1 + word2;
        int n = s.length();
        int best = 0;
        for (int i = 0; i < split; i++) {
            for (int j = split; j < n; j++) {
                char first = s.charAt(i), last = s.charAt(j);
                if (first == last) {
                    int middle = longestInside(s, i + 1, j - 1);
                    int length = middle + 2;
                    best = Math.max(best, length);
                }
            }
        }
        return best;
    }
}
