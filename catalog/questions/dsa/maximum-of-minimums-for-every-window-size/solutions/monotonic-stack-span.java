class Solution {
    public int[] maxOfMins(int[] arr) {
        int n = arr.length;
        final long NONE = -1000000000000000000L;
        int[] left = new int[n];
        int[] right = new int[n];
        Arrays.fill(left, -1);
        Arrays.fill(right, n);
        int[] stack = new int[n];
        int size = 0;
        for (int i = 0; i < n; i++) {
            while (size > 0 && arr[stack[size - 1]] >= arr[i]) {
                right[stack[--size]] = i;
            }
            left[i] = size > 0 ? stack[size - 1] : -1;
            stack[size++] = i;
        }
        long[] best = new long[n + 2];
        Arrays.fill(best, NONE);
        for (int i = 0; i < n; i++) {
            int first = left[i] + 1;
            int last = right[i] - 1;
            int span = last - first + 1;
            best[span] = Math.max(best[span], arr[i]);
        }
        for (int k = n - 1; k >= 1; k--) {
            long longer = best[k + 1];
            best[k] = Math.max(best[k], longer);
        }
        int[] out = new int[n];
        for (int k = 1; k <= n; k++) out[k - 1] = (int) best[k];
        return out;
    }
}
