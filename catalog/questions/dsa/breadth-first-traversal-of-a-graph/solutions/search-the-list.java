class Solution {
    public int[] breadthFirstOrder(int[][] adj) {
        int[] order = new int[adj.length];
        order[0] = 0;
        int size = 1;
        for (int i = 0; i < size; i++) {
            int u = order[i];
            for (int v : adj[u]) {
                if (!contains(order, size, v)) {
                    order[size++] = v;
                }
            }
        }
        return Arrays.copyOf(order, size);
    }

    private boolean contains(int[] order, int size, int v) {
        for (int k = 0; k < size; k++) {
            if (order[k] == v) {
                return true;
            }
        }
        return false;
    }
}
