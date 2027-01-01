class Solution {
    public boolean[] isAncestor(int[] parent, int[] xs, int[] ys) {
        boolean[] result = new boolean[xs.length];
        for (int i = 0; i < xs.length; i++) {
            int x = xs[i], y = ys[i];
            int v = y;
            boolean found = false;
            while (v != -1) {
                if (v == x) {
                    found = true;
                    break;
                }
                v = parent[v];
            }
            result[i] = found;
        }
        return result;
    }
}
