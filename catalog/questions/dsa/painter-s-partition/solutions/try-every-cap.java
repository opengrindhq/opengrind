import java.util.ArrayList;
import java.util.List;

class Solution {
    public int minPaintTime(int painters, int[] boards, int unitTime) {
        // The longest board goes to one painter, so no smaller cap can work. The sum of all the boards always does.
        long cap = 0;
        for (int board : boards) {
            cap = Math.max(cap, board);
        }
        while (true) {
            // Fill each painter in turn. A board opens a new painter only when it would push the open one over the cap.
            List<List<Integer>> runs = new ArrayList<>();
            List<Long> totals = new ArrayList<>();
            runs.add(new ArrayList<>());
            totals.add(0L);
            for (int board : boards) {
                long before = totals.get(totals.size() - 1);
                long grown = before + board;
                if (grown > cap) {
                    runs.add(new ArrayList<>());
                    totals.add((long) board);
                } else {
                    totals.set(totals.size() - 1, grown);
                }
                runs.get(runs.size() - 1).add(board);
            }
            int needed = runs.size();
            if (needed <= painters) {
                return (int) (cap * unitTime % 10000003L);
            }
            cap++;
        }
    }
}
