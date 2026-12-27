class Solution {
    public int stoneGameVii(int[] stones) {
        int total = 0;
        for (int stone : stones) total += stone;
        return best(stones, 0, stones.length - 1, total);
    }

    // The best gap for the player to move on stones[left..right], which add up to total.
    private int best(int[] stones, int left, int right, int total) {
        if (left == right) return 0;
        // A turn scores what is left after it. Then the other player moves first on that.
        int scoreLeft = total - stones[left];
        int afterLeft = best(stones, left + 1, right, scoreLeft);
        int takeLeft = scoreLeft - afterLeft;
        int scoreRight = total - stones[right];
        int afterRight = best(stones, left, right - 1, scoreRight);
        int takeRight = scoreRight - afterRight;
        int gap = Math.max(takeLeft, takeRight);
        return gap;
    }
}
