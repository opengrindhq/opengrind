class Solution {
    public int lengthAfterTransformations(String s, int t, int[] nums) {
        final long MOD = 1_000_000_007L;
        // step[c][d]: how many letters d one letter c turns into in a single transformation.
        long[][] power = new long[26][26];
        for (int c = 0; c < 26; c++) {
            for (int k = 1; k <= nums[c]; k++) power[c][(c + k) % 26] += 1;
        }
        // counts[d]: how many letters d the string has now. Apply the step t times by squaring it.
        long[] counts = new long[26];
        for (int i = 0; i < s.length(); i++) counts[s.charAt(i) - 'a']++;
        long e = t;
        while (e > 0) {
            if ((e & 1) == 1) {
                long[] next = new long[26];
                for (int c = 0; c < 26; c++) {
                    for (int d = 0; d < 26; d++) next[d] = (next[d] + counts[c] * power[c][d]) % MOD;
                }
                counts = next;
            }
            long[][] squared = new long[26][26];
            for (int i = 0; i < 26; i++) {
                for (int k = 0; k < 26; k++) {
                    for (int j = 0; j < 26; j++) {
                        squared[i][j] = (squared[i][j] + power[i][k] * power[k][j]) % MOD;
                    }
                }
            }
            power = squared;
            e >>= 1;
        }
        long total = 0;
        for (long x : counts) total = (total + x) % MOD;
        return (int) total;
    }
}
