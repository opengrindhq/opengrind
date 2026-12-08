class Solution {
    public int[] sortArray(int[] nums) {
        int n = nums.length;
        for (int start = n / 2 - 1; start >= 0; start--) siftDown(nums, start, n);
        for (int end = n - 1; end > 0; end--) {
            int tmp = nums[0];
            nums[0] = nums[end];
            nums[end] = tmp;
            siftDown(nums, 0, end);
        }
        return nums;
    }

    private void siftDown(int[] a, int root, int end) {
        while (true) {
            int child = 2 * root + 1;
            if (child >= end) return;
            if (child + 1 < end && a[child + 1] > a[child]) child++;
            if (a[root] >= a[child]) return;
            int tmp = a[root];
            a[root] = a[child];
            a[child] = tmp;
            root = child;
        }
    }
}
