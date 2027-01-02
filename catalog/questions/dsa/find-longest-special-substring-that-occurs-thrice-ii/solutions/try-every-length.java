class Solution {
    public int maximumLength(String s) {
        int n = s.length();
        int best = -1;
        // Three copies need three starts, so the length is at most n - 2.
        for (int size = 1; size <= n - 2; size++) {
            int[] counts = new int[26];
            int start = 0;  // where the current block of one letter begins
            for (int end = 0; end < n; end++) {
                if (s.charAt(end) != s.charAt(start)) start = end;
                // A copy ends here when the block has reached at least this size.
                if (end - start + 1 >= size) counts[s.charAt(end) - 'a']++;
            }
            int most = 0;
            for (int count : counts) most = Math.max(most, count);
            if (most >= 3) best = size;
        }
        return best;
    }
}
