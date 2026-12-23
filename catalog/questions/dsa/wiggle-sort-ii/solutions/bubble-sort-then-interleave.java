class Solution {
    public void wiggleSort(int[] nums) {
        int n = nums.length;
        int[] ordered = nums.clone();
        for (int end = n - 1; end > 0; end--) {
            for (int i = 0; i < end; i++) {
                if (ordered[i] > ordered[i + 1]) {
                    int bigger = ordered[i];
                    ordered[i] = ordered[i + 1];
                    ordered[i + 1] = bigger;
                }
            }
        }
        int half = (n + 1) / 2;  // how many values the smaller half holds
        int small = half - 1;
        int large = n - 1;
        for (int i = 0; i < n; i++) {
            int pick = i % 2 == 0 ? small-- : large--;  // the place in the sorted copy to take from
            nums[i] = ordered[pick];
        }
    }
}
