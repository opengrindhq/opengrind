class Solution {
    public double[] medianSlidingWindow(int[] nums, int k) {
        int[] window = Arrays.copyOf(nums, k);
        Arrays.sort(window);
        double[] out = new double[nums.length - k + 1];
        int mid = k / 2;
        for (int start = 0; start < out.length; start++) {
            int end = start + k - 1;  // the window is start..end
            if (start > 0) {
                // The window moved one place: take out the number that left, put in the one that entered.
                int gone = nums[start - 1];
                int drop = firstAtLeast(window, k, gone);
                System.arraycopy(window, drop + 1, window, drop, k - 1 - drop);
                int add = firstAtLeast(window, k - 1, nums[end]);
                System.arraycopy(window, add, window, add + 1, k - 1 - add);
                window[add] = nums[end];
            }
            double median;
            if (k % 2 == 1) {
                median = window[mid];
            } else {
                int other = mid - 1;  // an even window has two middles
                median = ((long) window[other] + window[mid]) / 2.0;
            }
            out[start] = median;
        }
        return out;
    }

    // Binary search in the first `size` numbers: the first position whose number is at least `value`.
    private int firstAtLeast(int[] window, int size, int value) {
        int low = 0, high = size;
        while (low < high) {
            int middle = (low + high) / 2;
            if (window[middle] < value) low = middle + 1;
            else high = middle;
        }
        return low;
    }
}
