class Solution {
    public int minIncrements(int[] values) {
        int[] finals = new int[3];
        int[] costs = new int[3];
        for (int r = 0; r < 3; r++) {
            finals[r] = values[0] + r;
            costs[r] = r;
        }
        for (int i = 1; i < values.length; i++) {
            int x = values[i];
            int[] newFinals = new int[3];
            int[] newCosts = new int[3];
            for (int r = 0; r < 3; r++) {
                int best = 1000000000;
                for (int s = 0; s < 3; s++) {
                    if (finals[s] != x + r) best = Math.min(best, costs[s]);
                }
                newFinals[r] = x + r;
                newCosts[r] = best + r;
            }
            for (int r = 0; r < 3; r++) {
                finals[r] = newFinals[r];
                costs[r] = newCosts[r];
            }
        }
        return Math.min(costs[0], Math.min(costs[1], costs[2]));
    }
}
