class Solution {
    public int findMaxValueOfEquation(int[][] points, int k) {
        int best = Integer.MIN_VALUE;
        int[] early = new int[points.length]; // early[i] = y - x: what point i adds as the earlier point of a pair
        // Indices, the one with the highest early score on top.
        PriorityQueue<Integer> heap = new PriorityQueue<>((a, b) -> Integer.compare(early[b], early[a]));
        for (int j = 0; j < points.length; j++) {
            int xj = points[j][0], yj = points[j][1];
            early[j] = yj - xj;
            int late = yj + xj; // what point j adds as the later point of a pair
            // Drop the top while it is too far away. x only grows, so it never comes back in reach.
            while (!heap.isEmpty() && xj - points[heap.peek()][0] > k) heap.poll();
            if (!heap.isEmpty()) {
                int i = heap.peek();
                int value = early[i] + late;
                best = Math.max(best, value);
            }
            heap.add(j);
        }
        return best;
    }
}
