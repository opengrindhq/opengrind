class Solution {
    public int jump(int[] nums) {
        int jumps = 0, reach = 0, edge = 0;
        for (int i = 0; i + 1 < nums.length; i++) {
            edge = Math.max(edge, i + nums[i]);
            if (i == reach) {
                jumps++;
                reach = edge;
            }
        }
        return jumps;
    }
}
