class Solution {
    public int minimumCoins(int[] prices) {
        int n = prices.length;
        int[] cost = new int[n + 2];
        // Oldest candidate (largest fruit number) at the front; costs rise towards the back.
        Deque<Integer> window = new ArrayDeque<>();
        window.addLast(n + 1);
        for (int f = n; f >= 1; f--) {
            if (f < n) {
                while (!window.isEmpty() && cost[window.peekLast()] >= cost[f + 1]) {
                    window.pollLast();
                }
                window.addLast(f + 1);
            }
            while (window.peekFirst() > 2 * f + 1) {
                window.pollFirst();
            }
            cost[f] = prices[f - 1] + cost[window.peekFirst()];
        }
        return cost[1];
    }
}
