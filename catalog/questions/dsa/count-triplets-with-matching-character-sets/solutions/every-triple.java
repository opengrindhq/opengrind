class Solution {
    public long countMatchingTriplets(String s) {
        int n = s.length();
        long total = 0;
        for (int m = 1; m < n; m++) { // the right piece starts at m, so j = m - 1
            int left = 0; // the letters of s[i..m-1], one bit each
            for (int i = m - 1; i >= 0; i--) {
                left |= 1 << (s.charAt(i) - 'a');
                int right = 0; // the letters of s[m..k], one bit each
                for (int k = m; k < n; k++) {
                    right |= 1 << (s.charAt(k) - 'a');
                    if (left == right) {
                        total++;
                    }
                }
            }
        }
        return total;
    }
}
