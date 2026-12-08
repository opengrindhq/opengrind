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
        int top = 0, bottom = m - 1, left = 0, right = n - 1;
        int k = 0;
        while (top <= bottom && left <= right && k < values.size()) {
            // One ring, clockwise from its top-left corner. Corners appear once.
            List<int[]> ring = new ArrayList<>();
            for (int c = left; c <= right; c++) ring.add(new int[] {top, c});
            for (int r = top + 1; r <= bottom; r++) ring.add(new int[] {r, right});
            if (top < bottom) {
                for (int c = right - 1; c >= left; c--) ring.add(new int[] {bottom, c});
            }
            if (left < right) {
                for (int r = bottom - 1; r > top; r--) ring.add(new int[] {r, left});
            }
            for (int[] cell : ring) {
                if (k == values.size()) break;
                grid[cell[0]][cell[1]] = values.get(k++);
            }
            top++;
            bottom--;
            left++;
            right--;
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
