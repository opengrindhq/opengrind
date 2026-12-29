class Solution {
    public int countQuadruplets(int[] nums) {
        Map<Integer, Integer> pairSums = new HashMap<>();
        int total = 0;
        int n = nums.length;
        for (int c = 0; c < n; c++) {
            if (c >= 2) {
                int b = c - 1;
                for (int a = 0; a < b; a++) {
                    int s = nums[a] + nums[b];
                    pairSums.merge(s, 1, Integer::sum);
                }
            }
            for (int d = c + 1; d < n; d++) {
                int need = nums[d] - nums[c];
                int found = pairSums.getOrDefault(need, 0);
                total += found;
            }
        }
        return total;
    }
}
