class Solution {
    public int thirdMax(int[] nums) {
        long[] top = {Long.MIN_VALUE, Long.MIN_VALUE, Long.MIN_VALUE};
        for (int x : nums) {
            long v = x;
            if (v == top[0] || v == top[1] || v == top[2]) continue;
            if (v > top[0]) {
                top[2] = top[1];
                top[1] = top[0];
                top[0] = v;
            } else if (v > top[1]) {
                top[2] = top[1];
                top[1] = v;
            } else if (v > top[2]) {
                top[2] = v;
            }
        }
        return (int) (top[2] == Long.MIN_VALUE ? top[0] : top[2]);
    }
}
