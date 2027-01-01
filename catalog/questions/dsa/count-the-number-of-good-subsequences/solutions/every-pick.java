class Solution {
    public int countGoodSubsequences(String s) {
        final long MOD = 1000000007L;
        int n = s.length();
        long total = 0;
        // Bit i of mask says whether position i is taken.
        for (long mask = 1; mask < (1L << n); mask++) {
            List<Integer> taken = new ArrayList<>();
            for (int i = 0; i < n; i++)
                if ((mask >> i & 1) == 1) taken.add(i);
            int[] uses = new int[26];
            for (int i : taken) uses[s.charAt(i) - 'a']++;
            int most = 0, least = n;
            for (int u : uses)
                if (u > 0) {
                    most = Math.max(most, u);
                    least = Math.min(least, u);
                }
            if (most == least) total++;
        }
        return (int) (total % MOD);
    }
}
