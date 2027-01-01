import java.util.Arrays;

class Solution {
    public int relinkCycle(int[] values, int entry) {
        int ref = values[entry];
        int[] ordered = values.clone();
        Arrays.sort(ordered);
        int best = -1;
        for (int i = 0; i < ordered.length; i++) {
            int v = ordered[i];
            if (v > ref) {
                best = 0;
                while (values[best] != v) {
                    best++;
                }
                break;
            }
        }
        return best;
    }
}
