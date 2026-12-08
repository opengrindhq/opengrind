class Solution {
    public String longestPrefix(String s) {
        int n = s.length();
        int[] best = new int[n];
        int k = 0;
        for (int i = 1; i < n; i++) {
            while (k > 0 && s.charAt(i) != s.charAt(k)) {
                k = best[k - 1];
            }
            if (s.charAt(i) == s.charAt(k)) {
                k++;
            }
            best[i] = k;
        }
        return s.substring(0, best[n - 1]);
    }
}
