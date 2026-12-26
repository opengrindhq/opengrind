class Solution {
    public int[] maxOfMins(int[] arr) {
        int n = arr.length;
        final long NONE = -1000000000000000000L;
        long[] best = new long[n + 1];
        Arrays.fill(best, NONE);
        for (int start = 0; start < n; start++) {
            int low = arr[start];
            for (int end = start; end < n; end++) {
                low = Math.min(low, arr[end]);
                int size = end - start + 1;
                if (low > best[size]) best[size] = low;
            }
        }
        int[] out = new int[n];
        for (int k = 1; k <= n; k++) out[k - 1] = (int) best[k];
        return out;
    }
}
