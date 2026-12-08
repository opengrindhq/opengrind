class Solution {
    public int minDominoRotations(int[] tops, int[] bottoms) {
        int best = -1;
        int[] candidates = {tops[0], bottoms[0]};
        for (int x : candidates) {
            boolean feasible = true;
            int topTurns = 0;
            int bottomTurns = 0;
            for (int i = 0; i < tops.length; i++) {
                if (tops[i] != x && bottoms[i] != x) {
                    feasible = false;
                    break;
                }
                if (tops[i] != x) topTurns++;
                if (bottoms[i] != x) bottomTurns++;
            }
            if (feasible) {
                int cost = Math.min(topTurns, bottomTurns);
                if (best == -1 || cost < best) best = cost;
            }
        }
        return best;
    }
}
