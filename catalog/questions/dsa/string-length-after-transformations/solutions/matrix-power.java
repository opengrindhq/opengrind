class Solution {
    public int lengthAfterTransformations(String s, int t, int[] nums) {
        final long MOD = 1_000_000_007L;
        // counts[c]: how many of letter c the string holds now, with a as 0 and z as 25.
        long[] counts = new long[26];
        for (int i = 0; i < s.length(); i++) counts[s.charAt(i) - 'a']++;
        // table[c][d]: how many letters d one letter c turns into after `size` transformations.
        long[][] table = new long[26][26];
        for (int c = 0; c < 26; c++) {
            for (int k = 1; k <= nums[c]; k++) table[c][(c + k) % 26] = 1;
        }
        for (int bit = 0; (1L << bit) <= t; bit++) {
            long size = 1L << bit;
            if (bit > 0) {
                // Twice as many transformations: half of them, then the other half.
                long[][] half = table;
                table = new long[26][26];
                for (int c = 0; c < 26; c++) {
                    for (int mid = 0; mid < 26; mid++) {
                        for (int d = 0; d < 26; d++) table[c][d] = (table[c][d] + half[c][mid] * half[mid][d]) % MOD;
                    }
                }
            }
            long needed = t & size;
            if (needed > 0) {
                long[] before = counts;
                counts = new long[26];
                for (int letter = 0; letter < 26; letter++) {
                    long many = before[letter];
                    for (int d = 0; d < 26; d++) counts[d] = (counts[d] + many * table[letter][d]) % MOD;
                }
            }
        }
        long total = 0;
        for (long count : counts) total = (total + count) % MOD;
        return (int) total;
    }
}
