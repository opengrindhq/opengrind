import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

class Solution {
    public int countUnguarded(int m, int n, int[][] guards, int[][] walls) {
        // A cell is kept as one number: row * n + column.
        Set<Integer> guardSet = new HashSet<>();
        Set<Integer> wallSet = new HashSet<>();
        for (int[] g : guards) guardSet.add(g[0] * n + g[1]);
        for (int[] w : walls) wallSet.add(w[0] * n + w[1]);
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        int count = 0;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                List<int[]> stops = new ArrayList<>(); // where each look from this cell ended
                if (guardSet.contains(r * n + c) || wallSet.contains(r * n + c)) continue;
                boolean guarded = false;
                for (int d = 0; d < 4 && !guarded; d++) {
                    int rr = r + dr[d], cc = c + dc[d];
                    while (rr >= 0 && rr < m && cc >= 0 && cc < n
                            && !wallSet.contains(rr * n + cc) && !guardSet.contains(rr * n + cc)) {
                        rr += dr[d];
                        cc += dc[d];
                    }
                    stops.add(new int[] {rr, cc});
                    boolean inside = rr >= 0 && rr < m && cc >= 0 && cc < n;
                    if (inside && guardSet.contains(rr * n + cc)) guarded = true;
                }
                if (!guarded) count++;
            }
        }
        return count;
    }
}
