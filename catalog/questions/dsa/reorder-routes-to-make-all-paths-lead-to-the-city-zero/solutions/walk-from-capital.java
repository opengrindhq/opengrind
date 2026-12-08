class Solution {
    public int minReorder(int n, int[][] connections) {
        List<List<int[]>> neighbours = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            neighbours.add(new ArrayList<>());
        }
        for (int[] road : connections) {
            neighbours.get(road[0]).add(new int[]{road[1], 1});
            neighbours.get(road[1]).add(new int[]{road[0], 0});
        }
        boolean[] seen = new boolean[n];
        seen[0] = true;
        Deque<Integer> pending = new ArrayDeque<>();
        pending.add(0);
        int changes = 0;
        while (!pending.isEmpty()) {
            int city = pending.poll();
            for (int[] edge : neighbours.get(city)) {
                int next = edge[0];
                if (!seen[next]) {
                    seen[next] = true;
                    changes += edge[1];
                    pending.add(next);
                }
            }
        }
        return changes;
    }
}
