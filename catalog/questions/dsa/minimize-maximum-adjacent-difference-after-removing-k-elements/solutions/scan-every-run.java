class Solution {
    public int minMaxGap(int[] values, int k) {
        int n = values.length;
        int kept = n - k; // how many values stay
        int[] gaps = new int[n - 1];
        for (int i = 0; i + 1 < n; i++) gaps[i] = values[i + 1] - values[i];
        int best = Integer.MAX_VALUE;
        for (int start = 0; start <= k; start++) {
            int end = start + kept - 1; // keep values[start..end]
            int largest = gaps[start];
            for (int i = start + 1; i < end; i++) largest = Math.max(largest, gaps[i]);
            best = Math.min(best, largest);
        }
        return best;
    }
}
