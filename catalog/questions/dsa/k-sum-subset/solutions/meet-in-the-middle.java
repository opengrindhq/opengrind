class Solution {
    public int maxSubsetSum(int[] arr, int k) {
        int half = arr.length / 2;
        long[] left = subsetSums(arr, 0, half, k);
        long[] right = subsetSums(arr, half, arr.length, k);
        long best = 0;
        int j = right.length - 1;
        for (long a : left) {
            // Too big with a is too big with every later left sum, so j never moves back up.
            while (j >= 0 && a + right[j] > k) j--;
            if (j < 0) break;
            long total = a + right[j];
            best = Math.max(best, total);
        }
        return (int) best;
    }

    private long[] subsetSums(int[] arr, int from, int to, int k) {
        long[] buf = new long[1 << (to - from)];
        int size = 1;
        for (int i = from; i < to; i++) {
            int count = size;
            for (int t = 0; t < count; t++) {
                long withX = buf[t] + arr[i];
                if (withX <= k) buf[size++] = withX;
            }
        }
        long[] sums = Arrays.copyOf(buf, size);
        Arrays.sort(sums);
        return sums;
    }
}
