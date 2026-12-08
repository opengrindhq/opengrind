class Solution {
    public int maxProfit(int[] present, int[] future, int budget) {
        int[] best = new int[budget + 1];
        for (int i = 0; i < present.length; i++) {
            int profit = future[i] - present[i];
            if (profit <= 0) continue;
            for (int money = budget; money >= present[i]; money--)
                best[money] = Math.max(best[money], best[money - present[i]] + profit);
        }
        return best[budget];
    }
}
