class Solution {
    public int[] countPoints(int[][] points, int[][] queries) {
        int[] answers = new int[queries.length];
        for (int j = 0; j < queries.length; j++) {
            long cx = queries[j][0], cy = queries[j][1], r = queries[j][2];
            int inside = 0;
            for (int[] point : points) {
                long dx = point[0] - cx, dy = point[1] - cy;
                if (dx * dx + dy * dy <= r * r) inside++;
            }
            answers[j] = inside;
        }
        return answers;
    }
}
