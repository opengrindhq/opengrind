class Solution {
    public int distinctLettersOnPaths(int n, String letters, int[][] edges, int[][] ops) {
        long MOD = 1000000007L;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        char[] names = letters.toCharArray();
        long total = 0, power = 1;
        for (int[] op : ops) {
            int a = op[1], b = op[2];
            if (op[0] == 1) {
                names[a] = (char) ('a' + b);
                continue;
            }
            int[] parent = new int[n];
            Arrays.fill(parent, -1);
            parent[a] = a;
            List<Integer> queue = new ArrayList<>();
            queue.add(a);
            for (int i = 0; i < queue.size(); i++) {
                int x = queue.get(i);
                for (int w : adj.get(x)) {
                    if (parent[w] == -1) {
                        parent[w] = x;
                        queue.add(w);
                    }
                }
            }
            int x = b;
            List<Integer> path = new ArrayList<>();
            path.add(x);
            while (x != a) {
                x = parent[x];
                path.add(x);
            }
            Set<Character> found = new TreeSet<>();
            for (int node : path) found.add(names[node]);
            long count = found.size();
            power = power * 3 % MOD;
            total = (total + count * power) % MOD;
        }
        return (int) total;
    }
}
