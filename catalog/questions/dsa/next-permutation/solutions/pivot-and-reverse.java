class Solution {
    public void nextPermutation(int[] nums) {
        int last = nums.length - 1;
        int tail = last;  // everything from tail on never rises: its largest order
        int i = tail - 1;
        while (i >= 0 && nums[i] >= nums[tail]) {
            tail = i;
            i--;
        }
        if (i >= 0) {
            int j = last;
            while (nums[j] <= nums[i]) {
                j--;
            }
            int t = nums[i];
            nums[i] = nums[j];
            nums[j] = t;
        }
        int lo = tail, hi = last;
        while (lo < hi) {
            int t = nums[lo];
            nums[lo] = nums[hi];
            nums[hi] = t;
            lo++;
            hi--;
        }
    }
}
