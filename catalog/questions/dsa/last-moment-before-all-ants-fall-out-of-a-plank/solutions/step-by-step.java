import java.util.*;

class Solution {
    public int getLastMoment(int n, int[] left, int[] right) {
        // Ants that meet turn around, which is the same as passing through each other: the positions are unchanged.
        List<int[]> ants = new ArrayList<>();
        for (int x : left) {
            if (x > 0) ants.add(new int[] {x, -1});
        }
        for (int x : right) {
            if (x < n) ants.add(new int[] {x, 1});
        }
        int last = 0;
        int t = 0;
        while (!ants.isEmpty()) {
            t++;
            List<int[]> stillWalking = new ArrayList<>();
            for (int[] ant : ants) {
                int d = ant[1];
                int x = ant[0] + d;
                if ((d == -1 && x == 0) || (d == 1 && x == n)) {
                    last = t;
                } else {
                    stillWalking.add(new int[] {x, d});
                }
            }
            ants = stillWalking;
        }
        return last;
    }
}
