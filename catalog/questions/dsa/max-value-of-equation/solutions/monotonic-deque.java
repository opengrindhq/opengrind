class Solution {
    public int findMaxValueOfEquation(int[][] points, int k) {
        long best = Long.MIN_VALUE;
        ArrayDeque<Integer> window = new ArrayDeque<>();  // indices, scores (y - x) decreasing front to back
        for (int j = 0; j < points.length; j++) {
            long xj = points[j][0], yj = points[j][1];
            while (!window.isEmpty() && xj - points[window.peekFirst()][0] > k) window.pollFirst();
            if (!window.isEmpty()) {
                int i = window.peekFirst();
                long value = (points[i][1] - points[i][0]) + yj + xj;
                best = Math.max(best, value);
            }
            long score = yj - xj;
            while (!window.isEmpty() && points[window.peekLast()][1] - points[window.peekLast()][0] <= score) {
                window.pollLast();
            }
            window.addLast(j);
        }
        return (int) best;
    }
}
