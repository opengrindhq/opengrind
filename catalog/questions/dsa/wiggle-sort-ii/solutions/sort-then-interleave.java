class Solution {
    public void wiggleSort(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int n = nums.length;
        int small = (n + 1) / 2 - 1;  // next value for an even position: the largest of the smaller half
        int large = n - 1;            // next value for an odd position: the largest of the larger half
        for (int i = 0; i < n; i++) {
            if (i % 2 == 0) nums[i] = ordered[small--];
            else nums[i] = ordered[large--];
        }
    }
}
