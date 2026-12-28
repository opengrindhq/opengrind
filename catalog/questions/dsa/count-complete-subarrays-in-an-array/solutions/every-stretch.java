class Solution {
    public int countCompleteSubarrays(int[] nums) {
        int n = nums.length;
        Set<Integer> all = new HashSet<>();
        for (int x : nums) all.add(x);
        int need = all.size();
        int total = 0;
        for (int start = 0; start < n; start++) {
            Set<Integer> seen = new HashSet<>();  // the different values in nums[start..end]
            int found = 0;
            for (int end = start; end < n; end++) {
                seen.add(nums[end]);
                if (seen.size() == need) found++;
            }
            total += found;
        }
        return total;
    }
}
