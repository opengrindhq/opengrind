class Solution {
    public int[] largestSubarray(int[] nums, int k) {
        int last = nums.length - k; // the last start with room for k numbers
        int[] best = Arrays.copyOfRange(nums, 0, k);
        for (int start = 1; start <= last; start++) {
            int[] window = Arrays.copyOfRange(nums, start, start + k);
            if (Arrays.compare(window, best) > 0) best = window; // spot by spot, from the first
        }
        return best;
    }
}
