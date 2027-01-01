class Solution {
    public int minOperations(int[] nums, int k) {
        Set<Integer> needed = new HashSet<>();
        for (int v = 1; v <= k; v++) {
            needed.add(v);
        }
        int ops = 0;
        for (int i = nums.length - 1; i >= 0; i--) {
            int value = nums[i];
            ops++;
            needed.remove(value);
            if (needed.isEmpty()) {
                return ops;
            }
        }
        return ops;
    }
}
