class Solution {
    public int[] applyRangeUpdates(int length, int[][] updates) {
        int[] diff = new int[length + 1];
        for (int[] update : updates) {
            int start = update[0], end = update[1], inc = update[2];
            int past = end + 1;
            diff[start] += inc;
            diff[past] -= inc;
        }
        int[] out = new int[length];
        int running = 0;
        for (int i = 0; i < length; i++) {
            running += diff[i];
            out[i] = running;
        }
        return out;
    }
}
