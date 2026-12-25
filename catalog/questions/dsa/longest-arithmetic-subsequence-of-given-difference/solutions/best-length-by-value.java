class Solution {
    public int longestSubsequence(int[] arr, int difference) {
        // longestEndingAt maps each value seen to the longest chain that ends at it.
        Map<Integer, Integer> longestEndingAt = new HashMap<>();
        int best = 0;
        for (int x : arr) {
            int wanted = x - difference;  // the only value that can come just before x
            int before = longestEndingAt.getOrDefault(wanted, 0);  // 0 when it hasn't appeared yet
            int length = before + 1;
            int kept = longestEndingAt.getOrDefault(x, 0);  // an earlier copy of x may have a length already
            longestEndingAt.put(x, Math.max(kept, length));
            best = Math.max(best, length);
        }
        return best;
    }
}
