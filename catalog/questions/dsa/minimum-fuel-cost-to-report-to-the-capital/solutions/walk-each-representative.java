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
        // Breadth-first from the capital, to learn each city's parent.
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
        // Each representative walks up to the capital, adding one to the count of every road on the way.
        int[] carried = new int[n];
        for (int city = 1; city < n; city++) {
            int v = city;
            while (v != 0) {
                carried[v] += 1;
                v = parent[v];
            }
        }
        long fuel = 0;
        // Road v joins city v to its parent.
        for (int v = 1; v < n; v++) {
            long people = carried[v];
            long cars = (people + seats - 1) / seats;  // rounded up: a car with a free seat still drives
            fuel += cars;
        }
        return fuel;
    }
}
