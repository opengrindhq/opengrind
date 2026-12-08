class Solution {
    public int[] sortMatrix(int[][] mat) {
        int n = mat.length;
        PriorityQueue<int[]> pq = new PriorityQueue<>((a, b) -> Integer.compare(a[0], b[0]));
        for (int r = 0; r < n; r++) {
            pq.add(new int[]{mat[r][0], r, 0});
        }
        int[] result = new int[n * n];
        int k = 0;
        while (!pq.isEmpty()) {
            int[] top = pq.poll();
            int r = top[1];
            int c = top[2];
            result[k++] = top[0];
            if (c + 1 < n) {
                pq.add(new int[]{mat[r][c + 1], r, c + 1});
            }
        }
        return result;
    }
}
