class Solution {
    public int maximumScore(int[] scores, int[][] edges) {
        int n = scores.length;
        List<List<Integer>> neighbours = new ArrayList<>();
        for (int i = 0; i < n; i++) neighbours.add(new ArrayList<>());
        for (int[] e : edges) {
            neighbours.get(e[0]).add(e[1]);
            neighbours.get(e[1]).add(e[0]);
        }
        int answer = -1;
        for (int[] e : edges) {
            int a = e[0], b = e[1];
            // The best sequence with a and b in the middle.
            int here = -1;
            int[] path = {};
            for (int[] middle : new int[][] {{a, b}, {b, a}}) {
                // u and v are the middle pair: x is next to u, y is next to v.
                int u = middle[0], v = middle[1];
                for (int x : neighbours.get(u)) {
                    if (x == v) continue;
                    for (int y : neighbours.get(v)) {
                        if (y == u || y == x) continue;
                        int total = scores[x] + scores[u] + scores[v] + scores[y];
                        if (total > here) {
                            here = total;
                            path = new int[] {x, u, v, y};
                        }
                    }
                }
            }
            answer = Math.max(answer, here);
        }
        return answer;
    }
}
