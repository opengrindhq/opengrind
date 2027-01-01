class Solution {
    public int minimumCost(int[] cost) {
        int n = cost.length;
        boolean[] taken = new boolean[n];
        int total = 0;
        for (int i = 0; i < n; i++) {
            // Scan the whole row for the most expensive candy still left.
            int best = -1;
            for (int j = 0; j < n; j++) {
                if (!taken[j] && (best == -1 || cost[j] > cost[best])) {
                    best = j;
                }
            }
            taken[best] = true;
            int price = cost[best];
            int spot = i % 3;  // its place in the deal: 0 and 1 are paid for, 2 is free
            if (spot != 2) {
                total += price;
            }
        }
        return total;
    }
}
