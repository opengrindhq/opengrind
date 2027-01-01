class Solution {
    public int[] distinctDifferenceArray(int[] nums) {
        int n = nums.length;
        int[] suffix = new int[n + 1];
        Set<Integer> seen = new HashSet<>();
        for (int i = n - 1; i >= 0; i--) {
            seen.add(nums[i]);
            suffix[i] = seen.size();
        }
        int[] diff = new int[n];
        Set<Integer> prefix = new HashSet<>();
        for (int i = 0; i < n; i++) {
            prefix.add(nums[i]);
            int left = prefix.size();
            int right = suffix[i + 1];
            int entry = left - right;
            diff[i] = entry;
        }
        return diff;
    }
}
