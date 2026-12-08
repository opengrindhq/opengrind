class Solution {
    public int maxScore(int[] nums) {
        int[] sorted = nums.clone();
        Arrays.sort(sorted);
        long total = 0;
        int score = 0;
        for (int i = sorted.length - 1; i >= 0; i--) {
            total += sorted[i];
            if (total > 0) score++;
        }
        return score;
    }
}
