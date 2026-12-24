class Solution {
    public List<Integer> findDisappearedNumbers(int[] nums) {
        int n = nums.length;
        List<Integer> missing = new ArrayList<>();
        for (int v = 1; v <= n; v++) {
            int i = 0;
            while (i < n && nums[i] != v) i++;
            if (i == n) missing.add(v);
        }
        return missing;
    }
}
