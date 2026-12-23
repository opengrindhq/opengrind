class Solution {
    public void rotate(int[] nums, int k) {
        int n = nums.length;
        int[] shifted = new int[n];
        for (int i = 0; i < n; i++) {
            int target = i + k;
            int place = target % n;  // past the end, carry on from the front
            shifted[place] = nums[i];
        }
        for (int i = 0; i < n; i++) {
            nums[i] = shifted[i];
        }
    }
}
