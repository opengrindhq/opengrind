class Solution {
    public boolean[] checkOrders(int n, int[][] edges, int[][] orders) {
        boolean[] results = new boolean[orders.length];
        for (int k = 0; k < orders.length; k++) {
            int[] order = orders[k];
            boolean ok = order.length == n;
            int[] pos = new int[n];  // pos[item] is where the item sits in this sequence; -1 means not seen yet
            Arrays.fill(pos, -1);
            if (ok) {
                for (int i = 0; i < order.length; i++) {
                    int item = order[i];
                    if (pos[item] != -1) {  // a repeat, so some other item must be missing
                        ok = false;
                        break;
                    }
                    pos[item] = i;
                }
            }
            if (ok) {
                for (int[] edge : edges) {
                    int a = edge[0], b = edge[1];
                    if (pos[a] >= pos[b]) {  // equal only when a is b, and that can't be satisfied either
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
