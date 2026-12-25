class Solution {
    public int findLHS(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int best = 0;
        int left = 0;
        for (int right = 0; right < ordered.length; right++) {
            int high = ordered[right];
            while (high - ordered[left] > 1) {
                left++;
            }
            int low = ordered[left];
            int spread = high - low;
            int length = right - left + 1;
            if (spread == 1) {
                best = Math.max(best, length);
            }
        }
        return best;
    }
}
