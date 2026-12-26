class Solution {
    private int[][] dist;
    private boolean[] visited;
    private long best;

    public long minTour(int[][] dist) {
        this.dist = dist;
        visited = new boolean[dist.length];
        visited[0] = true;
        best = -1;
        place(1, 0, 0);
        return best;
    }

    // `count` cities are visited, we stand in `here`, and the legs so far cost `out`. Try each unvisited city next.
    private void place(int count, int here, long out) {
        if (count == dist.length) {
            long home = dist[here][0];
            long total = out + home;
            if (best < 0 || total < best) best = total;
            return;
        }
        for (int city = 1; city < dist.length; city++) {
            if (visited[city]) continue;
            visited[city] = true;
            place(count + 1, city, out + dist[here][city]);
            visited[city] = false;
        }
    }
}
