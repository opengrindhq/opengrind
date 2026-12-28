class Solution {
    public List<List<Integer>> powerOfTwoSubarrays(int[] nums) {
        List<List<Integer>> result = new ArrayList<>();
        for (int start = 0; start < nums.length; start++) {
            int total = 0;
            for (int end = start; end < nums.length; end++) {
                total += nums[end];
                if (total > 0 && (total & (total - 1)) == 0) result.add(List.of(start, end));
            }
        }
        return result;
    }
}
