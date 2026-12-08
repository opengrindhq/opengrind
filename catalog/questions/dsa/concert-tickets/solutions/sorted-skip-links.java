class Solution {
    public int[] assignTickets(int[] prices, int[] budgets) {
        int[] order = prices.clone();
        Arrays.sort(order);
        int n = order.length;
        // Slot k stands for order[k - 1]; slot 0 means no unsold ticket is at or below it.
        int[] parent = new int[n + 1];
        for (int i = 0; i <= n; i++) parent[i] = i;
        int[] result = new int[budgets.length];
        for (int j = 0; j < budgets.length; j++) {
            int slot = find(parent, upperBound(order, budgets[j]));
            if (slot == 0) {
                result[j] = -1;
            } else {
                result[j] = order[slot - 1];
                parent[slot] = slot - 1;
            }
        }
        return result;
    }

    private static int find(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    private static int upperBound(int[] a, int value) {
        int lo = 0, hi = a.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (a[mid] <= value) lo = mid + 1; else hi = mid;
        }
        return lo;
    }
}
