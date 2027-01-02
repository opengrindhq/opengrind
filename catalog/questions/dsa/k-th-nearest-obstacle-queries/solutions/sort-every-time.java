class Solution {
    public int[] resultsArray(int[][] queries, int k) {
        List<Integer> seen = new ArrayList<>();
        int[] out = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int distance = Math.abs(queries[i][0]) + Math.abs(queries[i][1]);
            seen.add(distance);
            List<Integer> ordered = new ArrayList<>(seen);
            Collections.sort(ordered);
            int answer = ordered.size() >= k ? ordered.get(k - 1) : -1;
            out[i] = answer;
        }
        return out;
    }
}
