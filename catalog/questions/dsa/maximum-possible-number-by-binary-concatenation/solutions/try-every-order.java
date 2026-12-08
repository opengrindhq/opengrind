class Solution {
    public int maxGoodNumber(int[] nums) {
        int[][] orders = {{0, 1, 2}, {0, 2, 1}, {1, 0, 2}, {1, 2, 0}, {2, 0, 1}, {2, 1, 0}};
        int best = 0;
        for (int[] order : orders) {
            StringBuilder joined = new StringBuilder();
            for (int idx : order) joined.append(Integer.toBinaryString(nums[idx]));
            best = Math.max(best, Integer.parseInt(joined.toString(), 2));
        }
        return best;
    }
}
