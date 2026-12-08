class Solution {
    public int[] moveSubtree(int[] parent, int p, int q) {
        int[] result = parent.clone();
        boolean inside = false;
        for (int node = q; node != -1; node = parent[node]) {
            if (node == p) {
                inside = true;
                break;
            }
        }
        if (!inside) {
            result[p] = q;
        } else {
            result[q] = parent[p];
            result[p] = q;
        }
        return result;
    }
}
