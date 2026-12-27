import java.util.ArrayList;
import java.util.List;

class Solution {
    public int findMinMoves(int[] machines) {
        int n = machines.length;
        long total = 0;
        for (int count : machines) total += count;
        if (total % n != 0) return -1;
        long share = total / n;

        // What each machine has to pass to its left and to its right.
        long[] toLeft = new long[n];
        long[] toRight = new long[n];
        long have = 0;
        for (int gap = 0; gap < n - 1; gap++) {
            have += machines[gap];         // held by all the machines left of this gap
            long want = share * (gap + 1); // what those machines must end with
            long cross = Math.abs(have - want);
            if (have > want) toRight[gap] = cross;
            else toLeft[gap + 1] = cross;
        }

        long[] held = new long[n];
        long[] toPass = new long[n];
        for (int i = 0; i < n; i++) {
            held[i] = machines[i];
            toPass[i] = toLeft[i] + toRight[i];
        }
        long busiest = largest(toPass);
        int moves = 0;
        while (busiest > 0) {
            // Chosen before anything moves: a dress that arrives now can't be passed on until the next move.
            List<Integer> givers = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if (toPass[i] > 0 && held[i] > 0) givers.add(i);
            }
            for (int i : givers) {
                held[i]--;
                toPass[i]--;
                if (toRight[i] > 0) {
                    toRight[i]--;
                    held[i + 1]++;
                } else {
                    toLeft[i]--;
                    held[i - 1]++;
                }
            }
            busiest = largest(toPass);
            moves++;
        }
        return moves;
    }

    private long largest(long[] values) {
        long result = 0;
        for (long value : values) result = Math.max(result, value);
        return result;
    }
}
