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
        for (int i = n - 2; i >= 0; i--) {
            if (nums[i] < nums[i + 1]) {
                starting[i] = starting[i + 1] + 1;
            }
        }
        int best = 0;
        for (int j = 1; j < n; j++) {
            best = Math.max(best, Math.min(ending[j - 1], starting[j]));
        }
        return best;
    }
}
