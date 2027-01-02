import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    private List<Integer> jumpLengths(List<Integer> trip) {
        List<Integer> jumps = new ArrayList<>();
        for (int k = 1; k < trip.size(); k++) jumps.add(trip.get(k) - trip.get(k - 1));
        return jumps;
    }

    public int maxJump(int[] stones) {
        int last = stones[stones.length - 1];
        int middle = stones.length - 2; // the stones between the first and the last
        int best = last - stones[0]; // no jump can be longer
        // Each bit of `split` sends one middle stone to the trip out (1) or the trip back (0).
        double splits = Math.pow(2, middle);
        for (long split = 0; split < splits; split++) {
            List<Integer> out = new ArrayList<>(List.of(stones[0]));
            List<Integer> back = new ArrayList<>(List.of(stones[0]));
            for (int i = 0; i < middle; i++) {
                if (i < 63 && (split >> i) % 2 == 1) {
                    out.add(stones[i + 1]);
                } else {
                    back.add(stones[i + 1]);
                }
            }
            out.add(last);
            back.add(last);
            List<Integer> outJumps = jumpLengths(out);
            List<Integer> backJumps = jumpLengths(back);
            int cost = Math.max(Collections.max(outJumps), Collections.max(backJumps));
            best = Math.min(best, cost);
        }
        return best;
    }
}
