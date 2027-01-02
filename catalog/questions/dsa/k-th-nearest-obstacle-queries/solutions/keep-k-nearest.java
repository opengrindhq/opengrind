class Solution {
    public int[] resultsArray(int[][] queries, int k) {
        PriorityQueue<Integer> kept = new PriorityQueue<>(Collections.reverseOrder());  // a max-heap: the farthest on top
        int[] out = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int distance = Math.abs(queries[i][0]) + Math.abs(queries[i][1]);
            kept.add(distance);
            if (kept.size() > k) {
                kept.poll();  // one too many, so the farthest leaves
            }
            int answer = kept.size() == k ? kept.peek() : -1;
            out[i] = answer;
        }
        return out;
    }
}
