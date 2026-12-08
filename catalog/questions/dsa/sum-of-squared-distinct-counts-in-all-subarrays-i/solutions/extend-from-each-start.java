class Solution {
    public int sumCounts(int[] nums) {
        int total = 0;
        for (int start = 0; start < nums.length; start++) {
            Set<Integer> seen = new HashSet<>();
            for (int end = start; end < nums.length; end++) {
                seen.add(nums[end]);
                int distinct = seen.size();
                total += distinct * distinct;
            }
        }
        return total;
    }
}
