class Solution {
    public int lengthAfterTransformations(String s, int t) {
        final long MOD = 1_000_000_007L;
        // ways[i]: length of the string made from one z after i steps.
        long[] ways = new long[t + 1];
        ways[0] = 1;
        for (int i = 1; i <= t; i++) {
            ways[i] = i <= 25 ? 2 : (ways[i - 26] + ways[i - 25]) % MOD;
        }
        long[] counts = new long[26];
        for (char ch : s.toCharArray()) counts[ch - 'a']++;
        long total = 0;
        for (int c = 0; c < 26; c++) {
            int stepsToZ = 25 - c;
            long length = t >= stepsToZ ? ways[t - stepsToZ] : 1;
            total = (total + counts[c] * length) % MOD;
        }
        return (int) total;
    }
}
