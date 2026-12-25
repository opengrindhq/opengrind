class Solution {
    public long minimumFuelCost(int[][] roads, int seats) {
        int n = roads.length + 1;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            adj.add(new ArrayList<>());
        }
        for (int[] r : roads) {
            adj.get(r[0]).add(r[1]);
            adj.get(r[1]).add(r[0]);
        }
        // Breadth-first order from the capital: every city comes after its parent.
        int[] parent = new int[n];
        boolean[] seen = new boolean[n];
        int[] order = new int[n];
        int head = 0, tail = 0;
        order[tail++] = 0;
        seen[0] = true;
        while (head < tail) {
            int v = order[head++];
            for (int w : adj.get(v)) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    order[tail++] = w;
                }
            }
        }
        long[] below = new long[n];
        Arrays.fill(below, 1);
        long fuel = 0;
        // Children are handled before their parents, so each count is complete when it is used.
        for (int i = n - 1; i >= 1; i--) {
            int v = order[i];
            long people = below[v];
            long cars = (people + seats - 1) / seats;  // rounded up: a car with a free seat still drives
            fuel += cars;
            int p = parent[v];
            below[p] += people;
        }
        return fuel;
    }
}
