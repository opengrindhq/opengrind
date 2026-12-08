class Solution {
    public int maxFrequency(int[] nums, int k) {
        int[] values = nums.clone();
        Arrays.sort(values);
        long total = 0;
        int left = 0, best = 0;
        for (int right = 0; right < values.length; right++) {
            total += values[right];
            while ((long) values[right] * (right - left + 1) - total > k) {
                total -= values[left];
                left++;
            }
            best = Math.max(best, right - left + 1);
        }
        return best;
    }
}
