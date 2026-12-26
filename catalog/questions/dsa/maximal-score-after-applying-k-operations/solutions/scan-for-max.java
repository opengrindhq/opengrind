class Solution {
    public long maxKelements(int[] nums, int k) {
        int[] values = nums.clone();
        long score = 0;
        for (int move = 0; move < k; move++) {
            int best = 0;
            for (int i = 1; i < values.length; i++) {
                if (values[i] > values[best]) best = i;
            }
            int largest = values[best];
            score += largest;
            int reduced = (largest + 2) / 3;  // a third, rounded up
            values[best] = reduced;
        }
        return score;
    }
}
