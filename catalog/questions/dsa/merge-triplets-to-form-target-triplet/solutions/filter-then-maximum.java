class Solution {
    public boolean mergeTriplets(int[][] triplets, int[] target) {
        int[] best = {0, 0, 0};
        for (int[] t : triplets) {
            // A move never lowers a number, so a triplet above the target in any spot can never be used.
            if (t[0] <= target[0] && t[1] <= target[1] && t[2] <= target[2]) {
                for (int s = 0; s < 3; s++) best[s] = Math.max(best[s], t[s]);
            }
        }
        return best[0] == target[0] && best[1] == target[1] && best[2] == target[2];
    }
}
