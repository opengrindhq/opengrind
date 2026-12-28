class Solution {
    public int collectBalls(String colours, int[][] edges, int start, int finish) {
        int n = colours.length();
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }

        // Root the tree at finish: parent[v] is the next step towards finish.
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        List<Integer> order = new ArrayList<>();
        order.add(finish);
        for (int i = 0; i < order.size(); i++) {
            int v = order.get(i);
            for (int w : adj.get(v)) {
                if (w != parent[v]) {
                    parent[w] = v;
                    order.add(w);
                }
            }
        }

        boolean[] onRoute = new boolean[n];
        int route = -1;
        for (int v = start; v != -1; v = parent[v]) {
            onRoute[v] = true;
            route++;
        }

        // detour.get(v): the nodes from v up to the route, the route's own node left out.
        List<Set<Integer>> detour = new ArrayList<>();
        for (int i = 0; i < n; i++) detour.add(new HashSet<>());
        for (int v : order) {
            if (!onRoute[v]) {
                detour.get(v).addAll(detour.get(parent[v]));
                detour.get(v).add(v);
            }
        }

        List<Integer> reds = new ArrayList<>(), greens = new ArrayList<>(), blues = new ArrayList<>();
        for (int v = 0; v < n; v++) {
            if (colours.charAt(v) == 'R') reds.add(v);
            else if (colours.charAt(v) == 'G') greens.add(v);
            else blues.add(v);
        }
        int best = Integer.MAX_VALUE;
        for (int red : reds) {
            for (int green : greens) {
                for (int blue : blues) {
                    Set<Integer> aside = new HashSet<>(detour.get(red));
                    aside.addAll(detour.get(green));
                    aside.addAll(detour.get(blue));
                    int side = aside.size();  // one side edge above each of these nodes
                    int walk = route + 2 * side;
                    best = Math.min(best, walk);
                }
            }
        }
        return best == Integer.MAX_VALUE ? -1 : best + 3;
    }
}
