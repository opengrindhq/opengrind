class Solution {
    public int[] shortestDistanceAfterQueries(int n, int[][] queries) {
        List<List<Integer>> roadsFrom = new ArrayList<>();
        for (int city = 0; city < n; city++) {
            roadsFrom.add(new ArrayList<>());
        }
        for (int i = 0; i + 1 < n; i++) {
            roadsFrom.get(i).add(i + 1);
        }
        int[] answer = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            roadsFrom.get(queries[q][0]).add(queries[q][1]);
            int[] dist = new int[n];
            Arrays.fill(dist, n);
            dist[0] = 0;
            for (int city = 0; city < n - 1; city++) {
                for (int next : roadsFrom.get(city)) {
                    dist[next] = Math.min(dist[next], dist[city] + 1);
                }
            }
            answer[q] = dist[n - 1];
        }
        return answer;
    }
}
