class Solution {
    public int[] removeOrder(int[] parent, int[] rebellious) {
        int n = parent.length;
        boolean[] hasLoyalChild = new boolean[n];
        for (int v = 1; v < n; v++) {
            if (rebellious[v] == 0) hasLoyalChild[parent[v]] = true;
        }
        int[] order = new int[n];
        int count = 0;
        for (int v = 1; v < n; v++) {
            if (rebellious[v] == 1 && !hasLoyalChild[v]) order[count++] = v;
        }
        return Arrays.copyOf(order, count);
    }
}
