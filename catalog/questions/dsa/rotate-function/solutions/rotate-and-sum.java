class Solution {
    public long maxRotateFunction(int[] nums) {
        int n = nums.length;
        long best = 0;
        for (int k = 0; k < n; k++) {
            // Rotating by k brings the last k elements to the front.
            int[] rotated = new int[n];
            System.arraycopy(nums, n - k, rotated, 0, k);
            System.arraycopy(nums, 0, rotated, k, n - k);
            long value = 0;
            for (int i = 0; i < n; i++) value += (long) i * rotated[i];
            if (k == 0 || value > best) best = value;
        }
        return best;
    }
}
