class Solution {
    public boolean stoneGame(int[] piles) {
        long total = 0, evenPositions = 0;
        for (int i = 0; i < piles.length; i++) {
            total += piles[i];
            if (i % 2 == 0) {
                evenPositions += piles[i];
            }
        }
        return 2 * Math.max(evenPositions, total - evenPositions) > total;
    }
}
