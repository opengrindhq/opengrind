class Solution {
    public int[] shortestAlternatingPaths(int n, int[][] redEdges, int[][] blueEdges) {
        // out.get(c).get(v): the nodes reached from v by an edge of color c (0 red, 1 blue)
        List<List<Integer>> redOut = new ArrayList<>();
        List<List<Integer>> blueOut = new ArrayList<>();
        for (int v = 0; v < n; v++) {
            redOut.add(new ArrayList<>());
            blueOut.add(new ArrayList<>());
        }
        for (int[] e : redEdges) redOut.get(e[0]).add(e[1]);
        for (int[] e : blueEdges) blueOut.get(e[0]).add(e[1]);
        List<List<List<Integer>>> out = new ArrayList<>();
        out.add(redOut);
        out.add(blueOut);

        // dist[c][v]: fewest edges to reach v when the next edge must have color c
        int[][] dist = new int[2][n];
        for (int[] row : dist) Arrays.fill(row, -1);
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        for (int c = 0; c < 2; c++) {
            dist[c][0] = 0;
            queue.add(new int[] {0, c});
        }
        while (!queue.isEmpty()) {
            int[] state = queue.poll();
            int v = state[0], need = state[1], other = 1 - need;
            for (int w : out.get(need).get(v)) {
                if (dist[other][w] == -1) {
                    dist[other][w] = dist[need][v] + 1;
                    queue.add(new int[] {w, other});
                }
            }
        }

        int[] answer = new int[n];
        for (int x = 0; x < n; x++) {
            int best = -1;
            for (int c = 0; c < 2; c++) {
                if (dist[c][x] != -1 && (best == -1 || dist[c][x] < best)) best = dist[c][x];
            }
            answer[x] = best;
        }
        return answer;
    }
}
