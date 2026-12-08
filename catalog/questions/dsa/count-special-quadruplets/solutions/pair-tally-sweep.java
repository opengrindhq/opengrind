class Solution {
    public int countQuadruplets(int[] nums) {
        Map<Integer, Integer> pairSums = new HashMap<>();
        int total = 0;
        int n = nums.length;
        for (int c = 0; c < n; c++) {
            if (c >= 2) {
                int b = c - 1;
                for (int a = 0; a < b; a++) pairSums.merge(nums[a] + nums[b], 1, Integer::sum);
            }
            for (int d = c + 1; d < n; d++) {
                total += pairSums.getOrDefault(nums[d] - nums[c], 0);
            }
        }
        return total;
    }
}
