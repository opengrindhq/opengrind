class Solution {
    public int lengthAfterTransformations(String s, int t) {
        final long MOD = 1_000_000_007L;
        // ways[i]: how many letters one z has become after i steps.
        long[] ways = new long[t + 1];
        ways[0] = 1;
        for (int i = 1; i <= t; i++) {
            if (i <= 25) {
                // The z has split into a and b, and neither has had time to split again.
                ways[i] = 2;
            } else {
                // The a is a z again after 26 steps in all, the b after 25.
                int leftA = i - 26;
                int leftB = i - 25;
                long fromA = ways[leftA];
                long fromB = ways[leftB];
                long made = (fromA + fromB) % MOD;
                ways[i] = made;
            }
        }

        long[] counts = new long[26];
        for (char ch : s.toCharArray()) counts[ch - 'a']++;

        long total = 0;
        for (int c = 0; c < 26; c++) {
            long count = counts[c];
            if (count == 0) continue;
            char letter = (char) ('a' + c);
            int stepsToZ = 'z' - letter;
            int left = t - stepsToZ;
            // A letter that never reaches z is still one letter.
            long length = left >= 0 ? ways[left] : 1;
            long added = count * length;
            total = (total + added) % MOD;
        }
        return (int) total;
    }
}
