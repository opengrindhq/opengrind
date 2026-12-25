class Solution {
    public long maximumValueSum(int[] nums, int k, int[][] edges) {
        long total = 0;
        int gains = 0;
        long cheapestChange = -1;
        for (int x : nums) {
            int y = x ^ k;
            total += Math.max(x, y);
            if (y > x) {
                gains++;
            }
            long change = Math.abs((long) y - x);
            if (cheapestChange < 0 || change < cheapestChange) {
                cheapestChange = change;
            }
        }
        if (gains % 2 == 0) {
            return total;
        }
        // One node has to take its smaller value; the smallest gap costs the least.
        long answer = total - cheapestChange;
        return answer;
    }
}
