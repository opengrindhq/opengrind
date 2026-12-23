class Solution {
    public int maxScore(int[] cardPoints, int k) {
        int n = cardPoints.length;
        int best = 0;
        for (int leftCount = 0; leftCount <= k; leftCount++) {
            int rightCount = k - leftCount;
            int firstRight = n - rightCount;  // the first card taken from the right side
            int score = 0;
            for (int i = 0; i < leftCount; i++) score += cardPoints[i];
            for (int i = 0; i < rightCount; i++) score += cardPoints[firstRight + i];
            best = Math.max(best, score);
        }
        return best;
    }
}
