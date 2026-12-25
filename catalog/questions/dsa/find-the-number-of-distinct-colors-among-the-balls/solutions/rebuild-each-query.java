class Solution {
    public int[] queryResults(int limit, int[][] queries) {
        Map<Integer, Integer> colorOf = new HashMap<>();  // ball -> the color it wears now
        int[] result = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int ball = queries[i][0], color = queries[i][1];
            colorOf.put(ball, color);
            // Read every painted ball again after each query.
            Set<Integer> distinct = new HashSet<>(colorOf.values());
            result[i] = distinct.size();
        }
        return result;
    }
}
