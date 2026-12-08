class Solution {
    public int[] maxCoins(int[] heroes, int[] monsters, int[] coins) {
        int m = monsters.length;
        Integer[] order = new Integer[m];
        for (int i = 0; i < m; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(monsters[a], monsters[b]));
        int[] powers = new int[m];
        int[] totals = new int[m + 1];
        for (int k = 0; k < m; k++) {
            powers[k] = monsters[order[k]];
            totals[k + 1] = totals[k] + coins[order[k]];
        }
        int[] answer = new int[heroes.length];
        for (int j = 0; j < heroes.length; j++) {
            int lo = 0, hi = m;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                if (powers[mid] <= heroes[j]) lo = mid + 1; else hi = mid;
            }
            answer[j] = totals[lo];
        }
        return answer;
    }
}
