class Solution {
    public int[] countPoints(int[][] points, int[][] queries) {
        int[] answers = new int[queries.length];
        for (int j = 0; j < queries.length; j++) {
            int cx = queries[j][0], cy = queries[j][1], r = queries[j][2];
            int limit = r * r;
            int inside = 0;
            for (int[] point : points) {
                int dx = point[0] - cx;
                int dy = point[1] - cy;
                int squared = dx * dx + dy * dy;
                if (squared <= limit) inside++;
            }
            answers[j] = inside;
        }
        return answers;
    }
}
