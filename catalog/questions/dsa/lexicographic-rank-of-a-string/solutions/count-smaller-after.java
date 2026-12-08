class Solution {
    public int lexicographicRank(String s) {
        int n = s.length();
        long[] fact = new long[n + 1];
        fact[0] = 1;
        for (int k = 1; k <= n; k++) fact[k] = fact[k - 1] * k;
        long rank = 0;
        for (int i = 0; i < n; i++) {
            int smaller = 0;
            for (int j = i + 1; j < n; j++) if (s.charAt(j) < s.charAt(i)) smaller++;
            rank += smaller * fact[n - 1 - i];
        }
        return (int) (rank + 1);
    }
}
