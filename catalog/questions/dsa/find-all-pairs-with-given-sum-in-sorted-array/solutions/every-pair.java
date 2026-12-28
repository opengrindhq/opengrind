class Solution {
    public List<List<Integer>> findPairsWithSum(int[] nums, int target) {
        List<List<Integer>> result = new ArrayList<>();
        int n = nums.length;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int total = nums[i] + nums[j];
                if (total == target) result.add(Arrays.asList(nums[i], nums[j]));
            }
        }
        return result;
    }
}
