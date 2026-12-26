class Solution {
    public int minRemovals(int[] arr, int k) {
        int[] values = arr.clone();
        Arrays.sort(values);
        int n = values.length;
        int best = 0;
        int right = 0;
        for (int left = 0; left < n; left++) {
            // right is one past the last value at most k above values[left].
            while (right < n && (long) values[right] - values[left] <= k) {
                right++;
            }
            int kept = right - left;
            best = Math.max(best, kept);
        }
        return n - best;
    }
}
