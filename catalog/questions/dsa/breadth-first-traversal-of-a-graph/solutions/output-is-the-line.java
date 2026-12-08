class Solution {
    public int[] breadthFirstOrder(int[][] adj) {
        boolean[] seen = new boolean[adj.length];
        int[] order = new int[adj.length];
        seen[0] = true;
        order[0] = 0;
        int size = 1;
        for (int i = 0; i < size; i++) {
            for (int v : adj[order[i]]) {
                if (!seen[v]) {
                    seen[v] = true;
                    order[size++] = v;
                }
            }
        }
        return Arrays.copyOf(order, size);
    }
}
