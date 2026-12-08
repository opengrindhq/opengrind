class Solution {
    public boolean isKPalindrome(String s, int k) {
        int n = s.length();
        int[] nextRow = new int[n];
        for (int i = n - 1; i >= 0; i--) {
            int[] cur = new int[n];
            cur[i] = 1;
            for (int j = i + 1; j < n; j++) {
                if (s.charAt(i) == s.charAt(j)) {
                    cur[j] = nextRow[j - 1] + 2;
                } else {
                    cur[j] = Math.max(nextRow[j], cur[j - 1]);
                }
            }
            nextRow = cur;
        }
        return n - nextRow[n - 1] <= k;
    }
}
