class Solution {
    public int captureForts(int[] forts) {
        int best = 0;
        int last = -1;
        for (int i = 0; i < forts.length; i++) {
            if (forts[i] == 0) {
                continue;
            }
            if (last >= 0 && forts[last] != forts[i]) {
                best = Math.max(best, i - last - 1);
            }
            last = i;
        }
        return best;
    }
}
