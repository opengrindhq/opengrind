class Solution {
    public int bestRotation(int[] nums) {
        int n = nums.length;
        int bestK = 0, bestScore = -1;
        for (int k = 0; k < n; k++) {
            int[] rotated = new int[n];
            System.arraycopy(nums, k, rotated, 0, n - k);
            System.arraycopy(nums, 0, rotated, n - k, k);
            int score = 0;
            for (int pos = 0; pos < n; pos++) {
                int value = rotated[pos];
                if (value <= pos) score++;
            }
            // Only a higher score replaces the best, so a tie keeps the smaller rotation.
            if (score > bestScore) {
                bestK = k;
                bestScore = score;
            }
        }
        return bestK;
    }
}
