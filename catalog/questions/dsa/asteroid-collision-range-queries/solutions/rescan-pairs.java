import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] countSurvivors(int[] asteroids, int[] lefts, int[] rights) {
        int[] out = new int[lefts.length];
        for (int k = 0; k < lefts.length; k++) {
            int l = lefts[k], r = rights[k];
            List<Integer> seg = new ArrayList<>();
            for (int p = l; p <= r; p++) seg.add(asteroids[p]);
            while (true) {
                List<Integer> before = new ArrayList<>(seg);
                List<Integer> lost = new ArrayList<>(); // positions destroyed in this pass, the right one first
                for (int i = 0; i + 1 < before.size(); i++) {
                    if (before.get(i) > 0 && before.get(i + 1) < 0) {
                        int a = before.get(i), b = -before.get(i + 1);
                        if (a >= b) lost.add(i + 1);
                        if (a <= b) lost.add(i);
                        break;
                    }
                }
                if (lost.isEmpty()) break;
                for (int j : lost) seg.remove(j);
            }
            out[k] = seg.size();
        }
        return out;
    }
}
