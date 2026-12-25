class Solution {
    public int longestSubsequence(int[] arr, int difference) {
        // bestEndingAt[i] is the longest chain that ends at position i.
        int[] bestEndingAt = new int[arr.length];
        int best = 0;
        for (int i = 0; i < arr.length; i++) {
            int wanted = arr[i] - difference;
            int before = 0;
            for (int j = 0; j < i; j++) {
                if (arr[j] == wanted) {
                    before = Math.max(before, bestEndingAt[j]);
                }
            }
            bestEndingAt[i] = before + 1;
            best = Math.max(best, bestEndingAt[i]);
        }
        return best;
    }
}
