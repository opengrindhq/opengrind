class Solution {
    public List<Integer> findDisappearedNumbers(int[] nums) {
        int n = nums.length;
        for (int k = 0; k < n; k++) {
            int x = Math.abs(nums[k]);
            int i = x - 1;
            if (nums[i] > 0) nums[i] = -nums[i];
        }
        List<Integer> missing = new ArrayList<>();
        for (int v = 1; v <= n; v++) {
            if (nums[v - 1] > 0) missing.add(v);
        }
        return missing;
    }
}
