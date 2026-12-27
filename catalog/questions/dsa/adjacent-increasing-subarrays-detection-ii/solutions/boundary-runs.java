class Solution {
    public int maxIncreasingSubarrays(int[] nums) {
        int n = nums.length;
        // ending[i]: length of the strictly increasing run that ends at position i.
        int[] ending = new int[n];
        Arrays.fill(ending, 1);
        for (int i = 1; i < n; i++) {
            if (nums[i - 1] < nums[i]) {
                ending[i] = ending[i - 1] + 1;
            }
        }
        // starting[i]: length of the strictly increasing run that starts at position i.
        int[] starting = new int[n];
        Arrays.fill(starting, 1);
        for (int j = n - 2; j >= 0; j--) {
            if (nums[j] < nums[j + 1]) {
                starting[j] = starting[j + 1] + 1;
            }
        }
        int best = 0;
        for (int cut = 1; cut < n; cut++) {
            int left = ending[cut - 1];
            int right = starting[cut];
            // The second block starts at position cut, so one run ends just before the cut and one starts there.
            // Both blocks must fit, so the shorter run decides.
            int k = Math.min(left, right);
            best = Math.max(best, k);
        }
        return best;
    }
}
