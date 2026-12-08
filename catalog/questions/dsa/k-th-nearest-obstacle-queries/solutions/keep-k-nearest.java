class Solution {
    public int[] resultsArray(int[][] queries, int k) {
        PriorityQueue<Integer> kept = new PriorityQueue<>(Collections.reverseOrder());  // largest on top
        int[] out = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            kept.add(Math.abs(queries[i][0]) + Math.abs(queries[i][1]));
            if (kept.size() > k) {
                kept.poll();  // drop the farthest of the k nearest
            }
            out[i] = kept.size() == k ? kept.peek() : -1;
        }
        return out;
    }
}
