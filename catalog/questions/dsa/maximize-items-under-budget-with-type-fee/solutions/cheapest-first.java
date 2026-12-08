class Solution {
    public int maxItemsUnderBudget(int[] costs, int[] types, int budget, int fee) {
        int zeroCount = 0;
        for (int t : types) {
            if (t == 0) zeroCount++;
        }
        int[] zeroCosts = new int[zeroCount];
        int k = 0;
        for (int i = 0; i < costs.length; i++) {
            if (types[i] == 0) zeroCosts[k++] = costs[i];
        }
        Arrays.sort(zeroCosts);
        int best = countWithin(zeroCosts, budget);
        long room = (long) budget - fee;
        if (room >= 0) {
            int[] all = costs.clone();
            Arrays.sort(all);
            best = Math.max(best, countWithin(all, room));
        }
        return best;
    }

    private int countWithin(int[] sorted, long limit) {
        long total = 0;
        int count = 0;
        for (int cost : sorted) {
            if (total + cost > limit) break;
            total += cost;
            count++;
        }
        return count;
    }
}
