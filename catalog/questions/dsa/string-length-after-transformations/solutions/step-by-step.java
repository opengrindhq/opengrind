class Solution {
    public int lengthAfterTransformations(String s, int t, int[] nums) {
        final long MOD = 1_000_000_007L;
        // start[c]: how many of letter c the string starts with, with a as 0 and z as 25.
        long[] start = new long[26];
        for (int i = 0; i < s.length(); i++) start[s.charAt(i) - 'a']++;
        // counts[c]: the same, for the string as it is now.
        long[] counts = start;
        for (int step = 1; step <= t; step++) {
            long[] before = counts;
            counts = new long[26];
            for (int letter = 0; letter < 26; letter++) {
                if (before[letter] == 0) continue;
                // Every copy of this letter adds one to each of its next nums[letter] letters.
                for (int k = 1; k <= nums[letter]; k++) {
                    int next = (letter + k) % 26;
                    counts[next] = (counts[next] + before[letter]) % MOD;
                }
            }
        }
        long total = 0;
        for (long count : counts) total = (total + count) % MOD;
        return (int) total;
    }
}
