class Solution {
    public int kIncreasing(int[] arr, int k) {
        int n = arr.length;
        int kept = 0;
        int[] ends = new int[n];  // ends[m]: the smallest last value of m + 1 kept values
        for (int start = 0; start < k; start++) {
            // The positions start, start + k, ... form one chain that must not go down.
            int size = 0;  // how many of ends this chain uses
            for (int i = start; i < n; i += k) {
                int x = arr[i];
                int place = firstBigger(ends, size, x);
                ends[place] = x;
                if (place == size) size++;
            }
            kept += size;
        }
        return n - kept;
    }

    // The place of the first of the size ends that is bigger than x, or size when none is.
    private int firstBigger(int[] ends, int size, int x) {
        int lo = 0, hi = size;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (ends[mid] <= x) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    }
}
