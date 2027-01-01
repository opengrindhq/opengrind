import java.util.Arrays;

class Solution {
    public int countGreater(int[] counts, int k) {
        int[] ordered = counts.clone();
        Arrays.sort(ordered);
        int total = 0;
        for (int i = ordered.length - 1; i >= 0; i--) {
            int c = ordered[i];
            if (c <= k) break;
            total++;
        }
        return total;
    }
}
