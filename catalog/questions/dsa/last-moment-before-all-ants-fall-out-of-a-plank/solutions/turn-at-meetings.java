import java.util.*;

class Solution {
    public int getLastMoment(int n, int[] left, int[] right) {
        List<int[]> ants = new ArrayList<>();
        for (int x : left) {
            ants.add(new int[] {x, -1});
        }
        for (int x : right) {
            ants.add(new int[] {x, 1});
        }
        ants.sort((a, b) -> a[0] - b[0]);
        double[] at = new double[ants.size()]; // where each ant is, from left to right
        int[] way = new int[ants.size()]; // -1 walks left, 1 walks right
        for (int i = 0; i < at.length; i++) {
            at[i] = ants.get(i)[0];
            way[i] = ants.get(i)[1];
        }
        int first = 0, last = at.length - 1; // the ants still on the plank
        int t = 0;
        while (true) {
            if (at[first] == 0 && way[first] == -1) {
                at[first] = -1; // it fell off the left end
                first++;
            }
            if (at[last] == n && way[last] == 1) {
                at[last] = -1; // it fell off the right end
                last--;
            }
            if (first > last) {
                return t;
            }
            // One second is two half steps: ants one apart meet halfway between two positions.
            for (int half = 0; half < 2; half++) {
                for (int i = first; i <= last; i++) {
                    at[i] += way[i] * 0.5;
                }
                for (int i = first; i < last; i++) {
                    if (at[i] == at[i + 1]) { // they met, so both turn around
                        way[i] = -1;
                        way[i + 1] = 1;
                    }
                }
            }
            t++;
        }
    }
}
