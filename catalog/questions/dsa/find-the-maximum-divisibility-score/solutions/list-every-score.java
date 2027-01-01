class Solution {
    public int maxDivScore(int[] nums, int[] divisors) {
        int[] scores = new int[divisors.length];
        int top = -1;
        for (int i = 0; i < divisors.length; i++) {
            int score = 0;
            for (int x : nums) {
                int remainder = x % divisors[i];
                if (remainder == 0) {
                    score++;
                }
            }
            scores[i] = score;
            top = Math.max(top, score);
        }
        int bestDiv = -1;
        for (int i = 0; i < divisors.length; i++) {
            // Among the divisors with the top score, keep the smallest.
            if (scores[i] == top && (bestDiv == -1 || divisors[i] < bestDiv)) {
                bestDiv = divisors[i];
            }
        }
        return bestDiv;
    }
}
