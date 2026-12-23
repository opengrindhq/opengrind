class Solution {
    public int maxFrequency(int[] nums, int k) {
        int[] values = nums.clone();
        Arrays.sort(values);
        long total = 0;
        int left = 0, best = 0;
        for (int right = 0; right < values.length; right++) {
            long target = values[right];
            total += target;
            int size = right - left + 1;
            // The steps to raise every value in the window to the target, its largest value.
            long cost = target * size - total;
            while (cost > k) {
                total -= values[left];
                left++;
                size--;
                cost = target * size - total;
            }
            best = Math.max(best, size);
        }
        return best;
    }
}
