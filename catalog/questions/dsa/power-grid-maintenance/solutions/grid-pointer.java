class Solution {
    public int[] powerGridMaintenance(int c, int[][] connections, int[][] queries) {
        int[] parent = new int[c + 1];
        for (int i = 0; i <= c; i++) parent[i] = i;
        for (int[] e : connections) {
            int ra = find(parent, e[0]), rb = find(parent, e[1]);
            if (ra != rb) parent[ra] = rb;
        }
        List<List<Integer>> members = new ArrayList<>();
        for (int i = 0; i <= c; i++) members.add(new ArrayList<>());
        for (int s = 1; s <= c; s++) {
            int root = find(parent, s);
            members.get(root).add(s);
        }
        int[] ptr = new int[c + 1];
        boolean[] online = new boolean[c + 1];
        Arrays.fill(online, true);
        int[] out = new int[queries.length];
        int k = 0;
        for (int[] q : queries) {
            int t = q[0], x = q[1];
            if (t == 2) {
                online[x] = false;
                continue;
            }
            if (online[x]) {
                out[k++] = x;
                continue;
            }
            int r = find(parent, x);
            List<Integer> group = members.get(r);
            while (ptr[r] < group.size() && !online[group.get(ptr[r])]) ptr[r]++;
            int answer = ptr[r] < group.size() ? group.get(ptr[r]) : -1;
            out[k++] = answer;
        }
        return Arrays.copyOf(out, k);
    }

    private static int find(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
