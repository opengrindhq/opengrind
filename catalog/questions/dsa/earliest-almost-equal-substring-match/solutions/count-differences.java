class Solution {
    public int minStartingIndex(String s, String pattern) {
        int n = s.length(), m = pattern.length();
        for (int start = 0; start + m <= n; start++) {
            int first = m; // where the first different letter is; m while there is none
            int k = 0;
            while (k < m) {
                if (s.charAt(start + k) != pattern.charAt(k)) {
                    if (first < m) break; // a second difference: this start fails
                    first = k;
                }
                k++;
            }
            if (k == m) return start;
        }
        return -1;
    }
}
