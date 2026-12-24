class Solution {
    public int findMaxValueOfEquation(int[][] points, int k) {
        int best = Integer.MIN_VALUE;
        int[] early = new int[points.length]; // early[i] = y - x: what point i adds as the earlier point of a pair
        // Indices of points still worth pairing with, early scores falling from front to back.
        ArrayDeque<Integer> window = new ArrayDeque<>();
        for (int j = 0; j < points.length; j++) {
            int xj = points[j][0], yj = points[j][1];
            early[j] = yj - xj;
            int late = yj + xj; // what point j adds as the later point of a pair
            // x only grows, so a front that is too far away is out of reach for good.
            while (!window.isEmpty() && xj - points[window.peekFirst()][0] > k) window.pollFirst();
            if (!window.isEmpty()) {
                int i = window.peekFirst();
                int value = early[i] + late;
                best = Math.max(best, value);
            }
            // A point that scores no more than point j goes out of reach sooner, so it is never needed again.
            while (!window.isEmpty() && early[window.peekLast()] <= early[j]) window.pollLast();
            window.addLast(j);
        }
        return best;
    }
}
