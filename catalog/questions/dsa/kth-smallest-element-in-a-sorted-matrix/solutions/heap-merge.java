import java.util.*;

class Solution {
    public int kthSmallest(int[][] matrix, int k) {
        int n = matrix.length;
        // The front of a row is its first cell not taken yet. Only the fronts are kept.
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> Integer.compare(a[0], b[0]));
        for (int r = 0; r < n; r++) {
            heap.add(new int[]{matrix[r][0], r, 0});
        }
        int value = 0;
        for (int taken = 0; taken < k; taken++) {
            int[] top = heap.poll();
            value = top[0];
            int r = top[1], c = top[2];
            if (c + 1 < n) {
                int following = matrix[r][c + 1];
                heap.add(new int[]{following, r, c + 1});
            }
        }
        return value;
    }
}
