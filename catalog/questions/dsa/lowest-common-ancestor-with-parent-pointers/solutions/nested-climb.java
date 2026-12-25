class Solution {
    public int lowestCommonAncestor(int[] parent, int p, int q) {
        int a = p;
        while (a != -1) {
            int b = q;
            while (b != -1) {
                if (b == a) {
                    return a;
                }
                b = parent[b];
            }
            a = parent[a];
        }
        return -1;
    }
}
