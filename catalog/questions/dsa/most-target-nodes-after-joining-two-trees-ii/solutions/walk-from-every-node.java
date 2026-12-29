class Solution {
    public int[] maxTargetNodes(int[][] edges1, int[][] edges2) {
        List<List<Integer>> links1 = neighbours(edges1);
        List<List<Integer>> links2 = neighbours(edges2);
        int[] ownCounts = new int[links1.size()];
        for (int i = 0; i < links1.size(); i++) {
            int own = 0;
            for (int d : walk(links1, i)) {
                if (d % 2 == 0) own++;
            }
            ownCounts[i] = own;
        }
        int bestGain = 0;
        for (int partner = 0; partner < links2.size(); partner++) {
            int gain = 0;
            for (int d : walk(links2, partner)) {
                // i is one edge away from its partner, so it is one step further from every node than the partner is.
                int fromI = d + 1;
                if (fromI % 2 == 0) gain++;
            }
            bestGain = Math.max(bestGain, gain);
        }
        int[] answer = new int[ownCounts.length];
        for (int i = 0; i < answer.length; i++) answer[i] = ownCounts[i] + bestGain;
        return answer;
    }

    private static List<List<Integer>> neighbours(int[][] edges) {
        List<List<Integer>> links = new ArrayList<>();
        for (int i = 0; i <= edges.length; i++) links.add(new ArrayList<>());
        for (int[] e : edges) {
            links.get(e[0]).add(e[1]);
            links.get(e[1]).add(e[0]);
        }
        return links;
    }

    // The number of steps from start to every node of its tree.
    private static int[] walk(List<List<Integer>> links, int start) {
        int[] dist = new int[links.size()];
        Arrays.fill(dist, -1);
        dist[start] = 0;
        int[] queue = new int[links.size()];
        int head = 0;
        int tail = 0;
        queue[tail++] = start;
        while (head < tail) {
            int v = queue[head++];
            for (int u : links.get(v)) {
                if (dist[u] < 0) {
                    dist[u] = dist[v] + 1;
                    queue[tail++] = u;
                }
            }
        }
        return dist;
    }
}
