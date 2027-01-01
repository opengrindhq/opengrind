class Solution {
    public int findValueOfPartition(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int best = Integer.MAX_VALUE;
        for (int i = 1; i < ordered.length; i++) {
            int low = ordered[i - 1];
            int high = ordered[i];
            int gap = high - low;
            best = Math.min(best, gap);
        }
        return best;
    }
}
