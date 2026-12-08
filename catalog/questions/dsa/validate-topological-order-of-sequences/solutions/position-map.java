class Solution {
    public boolean[] checkOrders(int n, int[][] edges, int[][] orders) {
        boolean[] results = new boolean[orders.length];
        for (int k = 0; k < orders.length; k++) {
            int[] order = orders[k];
            boolean ok = order.length == n;
            int[] pos = new int[n];
            Arrays.fill(pos, -1);
            if (ok) {
                for (int i = 0; i < order.length; i++) {
                    if (pos[order[i]] != -1) {
                        ok = false;
                        break;
                    }
                    pos[order[i]] = i;
                }
            }
            if (ok) {
                for (int[] e : edges) {
                    if (pos[e[0]] >= pos[e[1]]) {
                        ok = false;
                        break;
                    }
                }
            }
            results[k] = ok;
        }
        return results;
    }
}
