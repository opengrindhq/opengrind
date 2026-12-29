class Solution {
    public long numberOfWays(String s) {
        int n = s.length();
        long ways = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                // The middle pick must be the other type.
                if (s.charAt(j) == s.charAt(i)) continue;
                for (int k = j + 1; k < n; k++) {
                    if (s.charAt(k) == s.charAt(i)) ways++;
                }
            }
        }
        return ways;
    }
}
