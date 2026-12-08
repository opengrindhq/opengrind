class Solution {
    public int longestSubsequence(int[] arr, int difference) {
        Map<Integer, Integer> longestEndingAt = new HashMap<>();
        int best = 0;
        for (int x : arr) {
            // The chain before x ends at x - difference, if that value appeared earlier.
            int length = longestEndingAt.getOrDefault(x - difference, 0) + 1;
            longestEndingAt.put(x, Math.max(longestEndingAt.getOrDefault(x, 0), length));
            best = Math.max(best, length);
        }
        return best;
    }
}
