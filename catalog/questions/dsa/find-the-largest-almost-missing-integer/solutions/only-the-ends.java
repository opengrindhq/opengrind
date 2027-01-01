class Solution {
    public int largestInteger(int[] nums, int k) {
        int n = nums.length;
        if (k == n) return Arrays.stream(nums).max().getAsInt(); // one window holds everything
        Map<Integer, Integer> copies = new HashMap<>();
        for (int value : nums) copies.merge(value, 1, Integer::sum);
        // With k = 1 every position is in one window. Otherwise only the two ends are.
        int[] candidates = k == 1 ? nums : new int[] {nums[0], nums[n - 1]};
        int best = -1;
        for (int x : candidates)
            if (copies.get(x) == 1 && x > best) best = x;
        return best;
    }
}
