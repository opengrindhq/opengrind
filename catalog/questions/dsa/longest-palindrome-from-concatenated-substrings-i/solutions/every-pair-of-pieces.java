class Solution {
    public int longestPalindrome(String s, String t) {
        // Every piece of s, the empty one included, is joined with every piece of t, the empty one included.
        String longest = "";
        int n = s.length(), m = t.length();
        for (int i = 0; i <= n; i++) {
            for (int j = i; j <= n; j++) {
                String first = s.substring(i, j);
                for (int k = 0; k <= m; k++) {
                    for (int l = k; l <= m; l++) {
                        String word = first + t.substring(k, l);
                        if (word.length() > longest.length() && isPalindrome(word)) longest = word;
                    }
                }
            }
        }
        return longest.length();
    }

    private static boolean isPalindrome(String w) {
        for (int a = 0, b = w.length() - 1; a < b; a++, b--) {
            if (w.charAt(a) != w.charAt(b)) return false;
        }
        return true;
    }
}
