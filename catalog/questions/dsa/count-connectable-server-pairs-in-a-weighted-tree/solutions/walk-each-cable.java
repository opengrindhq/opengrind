class Solution {
    public int[] countPairsOfConnectableServers(int[][] edges, int signalSpeed) {
        int n = edges.length + 1;
        // adj.get(v) holds {neighbor, cable length} pairs.
        List<List<long[]>> adj = new ArrayList<>();
        for (int v = 0; v < n; v++) {
            adj.add(new ArrayList<>());
        }
        for (int[] e : edges) {
            adj.get(e[0]).add(new long[] {e[1], e[2]});
            adj.get(e[1]).add(new long[] {e[0], e[2]});
        }
        int[] answer = new int[n];
        for (int center = 0; center < n; center++) {
            long total = 0, squares = 0;
            for (long[] cable : adj.get(center)) {
                // Servers behind this cable whose distance from the center is a multiple of the signal speed.
                long group = 0;
                // Each walk item: server, the server it came from, and its distance from the center.
                Deque<long[]> stack = new ArrayDeque<>();
                stack.push(new long[] {cable[0], center, cable[1]});
                while (!stack.isEmpty()) {
                    long[] item = stack.pop();
                    int v = (int) item[0];
                    long parent = item[1], dist = item[2];
                    long rest = dist % signalSpeed;
                    if (rest == 0) {
                        group++;
                    }
                    for (long[] next : adj.get(v)) {
                        if (next[0] != parent) {
                            stack.push(new long[] {next[0], v, dist + next[1]});
                        }
                    }
                }
                total += group;
                squares += group * group;
            }
            answer[center] = (int) ((total * total - squares) / 2);
        }
        return answer;
    }
}
