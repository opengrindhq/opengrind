class Solution {
    public int jump(int[] nums) {
        int jumps = 0;
        int end = 0;    // last cell of the block reached with `jumps` jumps
        int reach = 0;  // furthest cell one more jump can get to, from the cells scanned so far
        for (int i = 0; i < nums.length - 1; i++) {
            int far = i + nums[i];  // where the longest jump from here lands
            reach = Math.max(reach, far);
            if (i == end) {
                jumps++;
                end = reach;
            }
        }
        return jumps;
    }
}
