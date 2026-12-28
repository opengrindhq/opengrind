import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

class Solution {
    public boolean hasValidPath(char[][] grid) {
        int m = grid.length, n = grid[0].length;
        // balances[i * n + j]: every balance some path can have after the cell at row i, column j.
        List<Set<Integer>> balances = new ArrayList<>();
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                Set<Integer> arriving = new HashSet<>();
                if (i == 0 && j == 0) arriving.add(0);
                if (i > 0) arriving.addAll(balances.get((i - 1) * n + j));
                if (j > 0) arriving.addAll(balances.get(i * n + j - 1));
                int change = grid[i][j] == '(' ? 1 : -1;
                // A balance below zero is a path that has already failed: leave it out.
                Set<Integer> after = new HashSet<>();
                for (int b : arriving) {
                    if (b + change >= 0) after.add(b + change);
                }
                balances.add(after);
            }
        }
        return balances.get(m * n - 1).contains(0);
    }
}
