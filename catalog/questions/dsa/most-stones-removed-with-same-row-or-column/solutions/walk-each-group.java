import java.util.ArrayList;
import java.util.List;

class Solution {
    public int removeStones(int[][] stones) {
        int n = stones.length;
        boolean[] seen = new boolean[n];
        int removed = 0;
        for (int start = 0; start < n; start++) {
            if (seen[start]) {
                continue;
            }
            seen[start] = true;
            List<Integer> group = new ArrayList<>(); // in the order found; it grows while we go through it
            group.add(start);
            for (int i = 0; i < group.size(); i++) {
                int current = group.get(i);
                int x = stones[current][0], y = stones[current][1];
                for (int other = 0; other < n; other++) {
                    int row = stones[other][0], col = stones[other][1];
                    if (!seen[other] && (row == x || col == y)) {
                        seen[other] = true;
                        group.add(other);
                    }
                }
            }
            // Taken off last found first, every stone but the start still has its finder.
            removed += group.size() - 1;
        }
        return removed;
    }
}
