import java.util.*;

class Solution {
    public int[] sortMatrix(int[][] mat) {
        int n = mat.length;
        // The front of a row is its first value not taken yet. Only the fronts are kept.
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> Integer.compare(a[0], b[0]));
        for (int r = 0; r < n; r++) {
            heap.add(new int[]{mat[r][0], r, 0});
        }
        int[] result = new int[n * n];
        int size = 0;
        while (!heap.isEmpty()) {
            int[] top = heap.poll();
            int value = top[0], r = top[1], c = top[2];
            result[size++] = value;
            if (c + 1 < n) {
                int following = mat[r][c + 1];
                heap.add(new int[]{following, r, c + 1});
            }
        }
        return result;
    }
}
