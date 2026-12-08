class Solution {
    public boolean canSplitEqual(List<List<Integer>> adj, int k) {
        int n = adj.size();
        if (n % k != 0) return false;
        int need = n / k;
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        boolean[] seen = new boolean[n];
        int[] order = new int[n];
        int count = 0;
        int[] todo = new int[n];
        int top = 0;
        seen[0] = true;
        todo[top++] = 0;
        while (top > 0) {
            int u = todo[--top];
            order[count++] = u;
            for (int v : adj.get(u)) {
                if (!seen[v]) {
                    seen[v] = true;
                    parent[v] = u;
                    todo[top++] = v;
                }
            }
        }
        int[] size = new int[n];
        Arrays.fill(size, 1);
        int cuts = 0;
        for (int i = n - 1; i >= 0; i--) {
            int u = order[i];
            if (u != 0 && size[u] % need == 0) cuts++;
            if (parent[u] >= 0) size[parent[u]] += size[u];
        }
        return cuts == k - 1;
    }
}
