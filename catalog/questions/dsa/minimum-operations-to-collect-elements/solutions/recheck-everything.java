class Solution {
    public int minOperations(int[] nums, int k) {
        List<Integer> collected = new ArrayList<>();
        int ops = 0;
        for (int i = nums.length - 1; i >= 0; i--) {
            collected.add(nums[i]);
            ops++;
            // Start over: look through the whole collection for every value from 1 to k.
            List<Integer> missing = new ArrayList<>();
            for (int wanted = 1; wanted <= k; wanted++) {
                if (!collected.contains(wanted)) {
                    missing.add(wanted);
                }
            }
            if (missing.isEmpty()) {
                return ops;
            }
        }
        return ops;
    }
}
