class Solution {
    public int maximizeTheProfit(int n, int[][] offers) {
        List<List<int[]>> endingAt = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            endingAt.add(new ArrayList<>());
        }
        for (int[] offer : offers) {
            endingAt.get(offer[1]).add(new int[] {offer[0], offer[2]});
        }
        int[] best = new int[n + 1];
        for (int end = 0; end < n; end++) {
            best[end + 1] = best[end];
            for (int[] item : endingAt.get(end)) {
                best[end + 1] = Math.max(best[end + 1], best[item[0]] + item[1]);
            }
        }
        return best[n];
    }
}
