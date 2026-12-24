import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

class Solution {
    public boolean mergeTriplets(int[][] triplets, int[] target) {
        // A move never lowers a number, so a triplet above the target in any spot can never be used.
        List<int[]> fits = new ArrayList<>();
        for (int[] t : triplets) {
            if (t[0] <= target[0] && t[1] <= target[1] && t[2] <= target[2]) fits.add(t);
        }
        boolean answer = false;
        for (int[] start : fits) {
            int[] best = start.clone();
            for (int[] other : fits) {
                for (int s = 0; s < 3; s++) best[s] = Math.max(best[s], other[s]);
            }
            if (Arrays.equals(best, target)) answer = true;
        }
        return answer;
    }
}
