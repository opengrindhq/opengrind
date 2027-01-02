class Solution {
    public int maximumLength(String s) {
        int n = s.length();
        // For each letter, the three longest blocks seen so far, longest first.
        int[][] tops = new int[26][3];
        int start = 0;
        while (start < n) {
            char letter = s.charAt(start);
            int end = start;
            while (end < n && s.charAt(end) == letter) end++;
            int length = end - start;
            int[] top = tops[letter - 'a'];
            // Put the block in its place; the shorter one moves down, and a fourth drops out.
            for (int p = 0; p < 3; p++) {
                if (length > top[p]) {
                    int shorter = top[p];
                    top[p] = length;
                    length = shorter;
                }
            }
            start = end;
        }
        int best = -1;
        for (int[] top : tops) {
            int longest = top[0], second = top[1], third = top[2];
            // Three copies in one block, two and one, or one in each of three blocks.
            for (int k : new int[] {longest - 2, Math.min(longest - 1, second), third}) {
                if (k >= 1) best = Math.max(best, k);
            }
        }
        return best;
    }
}
