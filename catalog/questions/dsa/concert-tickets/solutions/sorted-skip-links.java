class Solution {
    public int[] assignTickets(int[] prices, int[] budgets) {
        int[] order = prices.clone();
        Arrays.sort(order);
        int n = order.length;
        // Slot k stands for order[k - 1]; slot 0 means no unsold ticket is left.
        // An unsold slot points to itself, a sold one to a slot before it.
        int[] parent = new int[n + 1];
        for (int i = 0; i <= n; i++) parent[i] = i;
        int[] result = new int[budgets.length];
        for (int j = 0; j < budgets.length; j++) {
            int reach = upperBound(order, budgets[j]);  // the last slot within budget
            int slot = reach;
            while (parent[slot] != slot) {
                int at = slot;
                int link = parent[at];
                parent[at] = parent[link];  // skip a slot, so the next walk is shorter
                slot = parent[at];
            }
            int paid = -1;
            if (slot > 0) {
                paid = order[slot - 1];
                parent[slot] = slot - 1;
            }
            result[j] = paid;
        }
        return result;
    }

    private static int upperBound(int[] order, int budget) {
        int lo = 0, hi = order.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (order[mid] <= budget) lo = mid + 1; else hi = mid;
        }
        return lo;
    }
}
