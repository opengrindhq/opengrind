import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] shortestDistanceAfterQueries(int n, int[][] queries) {
        // into[city] lists the cities that have a new road ending at that city.
        List<List<Integer>> into = new ArrayList<>();
        for (int c = 0; c < n; c++) {
            into.add(new ArrayList<>());
        }
        int[] answer = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int u = queries[i][0], v = queries[i][1];
            into.get(v).add(u);
            int[] dist = new int[n];
            for (int city = 1; city < n; city++) {
                int best = dist[city - 1] + 1;
                for (int start : into.get(city)) {
                    best = Math.min(best, dist[start] + 1);
                }
                dist[city] = best;
            }
            answer[i] = dist[n - 1];
        }
        return answer;
    }
}
