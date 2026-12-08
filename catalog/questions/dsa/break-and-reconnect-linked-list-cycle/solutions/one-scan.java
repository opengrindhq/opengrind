class Solution {
    public int relinkCycle(int[] values, int entry) {
        int ref = values[entry];
        int best = -1;
        for (int i = 0; i < values.length; i++) {
            if (values[i] > ref && (best == -1 || values[i] < values[best])) {
                best = i;
            }
        }
        return best;
    }
}
