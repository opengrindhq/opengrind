import java.util.*;

class Solution {
    public List<List<Integer>> spiralMatrix(int m, int n, ListNode head) {
        List<Integer> values = new ArrayList<>();
        for (ListNode node = head; node != null; node = node.next) {
            values.add(node.val);
        }
        int[][] grid = new int[m][n];
        for (int[] row : grid) {
            Arrays.fill(row, -1);
        }
        // Each cell is a (row, col) pair. Take the top row, then turn what is left a quarter turn
        // anticlockwise so its right side becomes the new top, and repeat.
        List<List<int[]>> rest = new ArrayList<>();
        for (int r = 0; r < m; r++) {
            List<int[]> row = new ArrayList<>();
            for (int c = 0; c < n; c++) row.add(new int[] {r, c});
            rest.add(row);
        }
        List<int[]> order = new ArrayList<>();
        while (!rest.isEmpty()) {
            List<int[]> topRow = rest.get(0);
            order.addAll(topRow);
            List<List<int[]>> turned = new ArrayList<>();
            if (rest.size() > 1) {
                for (int c = topRow.size() - 1; c >= 0; c--) {
                    List<int[]> row = new ArrayList<>();
                    for (int r = 1; r < rest.size(); r++) row.add(rest.get(r).get(c));
                    turned.add(row);
                }
            }
            rest = turned;
        }
        for (int k = 0; k < values.size() && k < order.size(); k++) {
            grid[order.get(k)[0]][order.get(k)[1]] = values.get(k);
        }
        List<List<Integer>> result = new ArrayList<>();
        for (int[] row : grid) {
            List<Integer> line = new ArrayList<>();
            for (int v : row) line.add(v);
            result.add(line);
        }
        return result;
    }
}
