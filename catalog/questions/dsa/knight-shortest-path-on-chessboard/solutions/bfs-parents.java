class KnightRoutes {
    private static final int[] DR = {1, 2, 2, 1, -1, -2, -2, -1};
    private static final int[] DC = {2, 1, -1, -2, -2, -1, 1, 2};
    private final int rows;
    private final int cols;
    private int[] dist;
    private List<List<Integer>> parents;

    public KnightRoutes(int rows, int cols) {
        this.rows = rows;
        this.cols = cols;
    }

    public int shortestLength(int start, int target) {
        search(start);
        return dist[target];
    }

    public int[] shortestPath(int start, int target) {
        search(start);
        if (dist[target] < 0) return new int[0];
        LinkedList<Integer> path = new LinkedList<>();
        int square = target;
        path.addFirst(square);
        while (square != start) {
            square = parents.get(square).get(0);
            path.addFirst(square);
        }
        int[] out = new int[path.size()];
        int i = 0;
        for (int x : path) out[i++] = x;
        return out;
    }

    public List<List<Integer>> allShortestPaths(int start, int target) {
        search(start);
        List<List<Integer>> result = new ArrayList<>();
        if (dist[target] >= 0) walk(start, target, new ArrayList<>(), result);
        return result;
    }

    private void walk(int start, int square, List<Integer> backward, List<List<Integer>> result) {
        backward.add(square);
        if (square == start) {
            List<Integer> path = new ArrayList<>(backward);
            Collections.reverse(path);
            result.add(path);
        } else {
            for (int p : parents.get(square)) walk(start, p, backward, result);
        }
        backward.remove(backward.size() - 1);
    }

    private void search(int start) {
        int size = rows * cols;
        dist = new int[size];
        Arrays.fill(dist, -1);
        parents = new ArrayList<>();
        for (int i = 0; i < size; i++) parents.add(new ArrayList<>());
        dist[start] = 0;
        Deque<Integer> queue = new ArrayDeque<>();
        queue.add(start);
        while (!queue.isEmpty()) {
            int square = queue.poll();
            int r = square / cols, c = square % cols;
            int moves = dist[square] + 1;
            for (int k = 0; k < 8; k++) {
                int nr = r + DR[k], nc = c + DC[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                int nxt = nr * cols + nc;
                if (dist[nxt] == -1) {
                    dist[nxt] = moves;
                    parents.get(nxt).add(square);
                    queue.add(nxt);
                } else if (dist[nxt] == moves) {
                    parents.get(nxt).add(square);
                }
            }
        }
    }
}
