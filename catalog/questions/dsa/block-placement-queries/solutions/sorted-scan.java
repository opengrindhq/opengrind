import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    public boolean[] getResults(int[][] queries) {
        List<Integer> obstacles = new ArrayList<>();
        int checks = 0;
        for (int[] query : queries) if (query[0] == 2) checks++;
        boolean[] results = new boolean[checks];
        int next = 0;
        for (int[] query : queries) {
            if (query[0] == 1) {
                int at = Collections.binarySearch(obstacles, query[1]);
                obstacles.add(at < 0 ? -at - 1 : at, query[1]);
                continue;
            }
            int x = query[1], block = query[2];
            // Each piece is where it starts, where it ends and its length.
            List<int[]> pieces = new ArrayList<>();
            int start = 0;
            for (int spot : obstacles) {
                if (spot >= x) break;
                pieces.add(new int[] {start, spot, spot - start});
                start = spot;
            }
            pieces.add(new int[] {start, x, x - start});
            int widest = 0;
            for (int[] piece : pieces) widest = Math.max(widest, piece[2]);
            boolean fits = widest >= block;
            results[next++] = fits;
        }
        return results;
    }
}
