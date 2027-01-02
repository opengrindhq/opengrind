class Solution {
    public int minimumCoins(int[] prices) {
        int n = prices.length;
        // cost[f] is the fewest coins to own fruits f up to n, given that fruit f is bought. Past the end, cost is 0.
        int[] cost = new int[n + 2];
        // Candidates for the next purchase, oldest (largest number) at the front. Costs rise towards the back.
        Deque<Integer> window = new ArrayDeque<>();
        window.addLast(n + 1);
        for (int f = n; f >= 1; f--) {
            int price = prices[f - 1];
            int reach = Math.min(2 * f + 1, n + 1); // the next purchase comes no later than this; n + 1 means there is none
            if (f < n) {
                int newer = f + 1;
                while (!window.isEmpty() && cost[window.peekLast()] >= cost[newer]) {
                    window.pollLast(); // no cheaper than newer, and it goes out of reach sooner
                }
                window.addLast(newer);
            }
            while (window.peekFirst() > reach) {
                window.pollFirst(); // out of reach for f, and for every smaller fruit too
            }
            int pick = window.peekFirst();
            int total = price + cost[pick];
            cost[f] = total;
        }
        return cost[1];
    }
}
