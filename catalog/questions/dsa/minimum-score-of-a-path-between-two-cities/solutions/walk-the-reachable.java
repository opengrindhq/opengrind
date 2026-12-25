class Solution {
    public int minScore(int n, int[][] roads) {
        List<List<int[]>> adjacent = new ArrayList<>();
        for (int i = 0; i <= n; i++) {
            adjacent.add(new ArrayList<>());
        }
        for (int[] road : roads) {
            adjacent.get(road[0]).add(new int[]{road[1], road[2]});
            adjacent.get(road[1]).add(new int[]{road[0], road[2]});
        }

        boolean[] seen = new boolean[n + 1];
        seen[1] = true;
        Deque<Integer> pending = new ArrayDeque<>();
        pending.add(1);
        int shortest = Integer.MAX_VALUE;
        while (!pending.isEmpty()) {
            int city = pending.poll();
            for (int[] edge : adjacent.get(city)) {
                int other = edge[0], length = edge[1];
                // A route may reuse roads, so every road the walk touches counts.
                shortest = Math.min(shortest, length);
                if (!seen[other]) {
                    seen[other] = true;
                    pending.add(other);
                }
            }
        }
        return shortest;
    }
}
