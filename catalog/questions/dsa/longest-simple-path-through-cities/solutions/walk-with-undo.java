class Solution {
    public int longestRoute(int cities, int[][] routes, int start, int goal) {
        List<List<Integer>> graph = new ArrayList<>();
        for (int i = 0; i < cities; i++) graph.add(new ArrayList<>());
        for (int[] r : routes) graph.get(r[0]).add(r[1]);
        boolean[] onPath = new boolean[cities];
        int[] best = {0};
        walk(graph, onPath, start, goal, 1, best);
        return best[0];
    }

    private void walk(List<List<Integer>> graph, boolean[] onPath, int city, int goal, int count, int[] best) {
        if (city == goal) {
            best[0] = Math.max(best[0], count);
            return;
        }
        onPath[city] = true;
        for (int nextCity : graph.get(city)) {
            if (!onPath[nextCity]) walk(graph, onPath, nextCity, goal, count + 1, best);
        }
        onPath[city] = false;
    }
}
