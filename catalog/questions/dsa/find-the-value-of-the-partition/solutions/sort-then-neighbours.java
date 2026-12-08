class Solution {
    public int findValueOfPartition(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int best = Integer.MAX_VALUE;
        for (int i = 1; i < ordered.length; i++) {
            best = Math.min(best, ordered[i] - ordered[i - 1]);
        }
        return best;
    }
}
