class Solution {
    private int[][] cost;
    private int[] cheapest;
    private int[] picks;
    private int best;

    public int connectTwoGroups(int[][] cost) {
        this.cost = cost;
        // cheapest[j]: the least price of any link to second-group point j
        cheapest = cost[0].clone();
        for (int[] row : cost) {
            for (int j = 0; j < row.length; j++) cheapest[j] = Math.min(cheapest[j], row[j]);
        }
        picks = new int[cost.length];
        best = Integer.MAX_VALUE;
        pick(0, 0);
        return best;
    }

    private void pick(int i, int paid) {
        if (i == cost.length) {
            // a second-group point that nobody picked takes its own cheapest link
            int extra = 0;
            for (int j = 0; j < cheapest.length; j++) {
                boolean picked = false;
                for (int p : picks) picked |= p == j;
                if (!picked) extra += cheapest[j];
            }
            int total = paid + extra;
            best = Math.min(best, total);
            return;
        }
        for (int j = 0; j < cheapest.length; j++) {
            picks[i] = j;
            pick(i + 1, paid + cost[i][j]);
        }
    }
}
