class Solution {
    public int[] maxCoins(int[] heroes, int[] monsters, int[] coins) {
        int m = monsters.length;
        // Sort positions, so each monster keeps its own coins.
        Integer[] order = new Integer[m];
        for (int i = 0; i < m; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(monsters[a], monsters[b]));
        int[] powers = new int[m];
        int[] rewards = new int[m];
        int[] totals = new int[m + 1]; // totals[k] is the coins of the k weakest monsters
        for (int k = 0; k < m; k++) {
            powers[k] = monsters[order[k]];
            rewards[k] = coins[order[k]];
            totals[k + 1] = totals[k] + rewards[k];
        }

        int[] answer = new int[heroes.length];
        for (int j = 0; j < heroes.length; j++) {
            int hero = heroes[j];
            // The hero beats the first lo monsters, and none from index hi on.
            int lo = 0, hi = m;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                if (powers[mid] <= hero) lo = mid + 1;
                else hi = mid;
            }
            answer[j] = totals[lo];
        }
        return answer;
    }
}
