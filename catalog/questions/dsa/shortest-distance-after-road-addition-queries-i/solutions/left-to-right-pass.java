class Solution {
    public int[] shortestDistanceAfterQueries(int n, int[][] queries) {
        final int unreachable = n;  // more than any real distance
        List<List<Integer>> roadsFrom = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            roadsFrom.add(new ArrayList<>());
        }
        for (int i = 0; i + 1 < n; i++) {
            roadsFrom.get(i).add(i + 1);
        }
        int[] answer = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int u = queries[q][0], v = queries[q][1];
            roadsFrom.get(u).add(v);
            int[] dist = new int[n];
            Arrays.fill(dist, unreachable);
            dist[0] = 0;
            for (int city = 0; city < n - 1; city++) {
                // Every road into this city starts at a lower number, so dist[city] is final.
                for (int target : roadsFrom.get(city)) {
                    int steps = dist[city] + 1;
                    if (steps < dist[target]) {
                        dist[target] = steps;
                    }
                }
            }
            answer[q] = dist[n - 1];
        }
        return answer;
    }
}
