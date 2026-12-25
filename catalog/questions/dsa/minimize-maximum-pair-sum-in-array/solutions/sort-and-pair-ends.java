class Solution {
    public int minPairSum(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int n = ordered.length;
        int half = n / 2;
        int best = 0;
        for (int i = 0; i < half; i++) {
            int j = n - 1 - i;
            int smaller = ordered[i];
            int larger = ordered[j];
            int score = smaller + larger;
            // The answer is the largest score, which may come from any pair.
            best = Math.max(best, score);
        }
        return best;
    }
}
