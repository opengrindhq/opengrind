class Solution {
    public int sumSubtreeXor(int[] parent, int[] value) {
        int n = parent.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        int root = 0;
        for (int i = 0; i < n; i++) {
            if (parent[i] == -1) root = i;
            else children.get(parent[i]).add(i);
        }
        int[] order = new int[n];
        int head = 0, tail = 0;
        order[tail++] = root;
        while (head < tail) {
            int u = order[head++];
            for (int c : children.get(u)) order[tail++] = c;
        }
        int[] sub = value.clone();
        for (int k = n - 1; k >= 0; k--) {
            int v = order[k];
            if (v != root) {
                int up = parent[v];
                sub[up] ^= sub[v];
            }
        }
        long total = 0;
        for (int x : sub) total += x;
        return (int) (total % 1000000007L);
    }
}
