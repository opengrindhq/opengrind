class Solution {
    public int minPairSum(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int n = ordered.length;
        int best = 0;
        for (int i = 0; i < n / 2; i++) best = Math.max(best, ordered[i] + ordered[n - 1 - i]);
        return best;
    }
}
