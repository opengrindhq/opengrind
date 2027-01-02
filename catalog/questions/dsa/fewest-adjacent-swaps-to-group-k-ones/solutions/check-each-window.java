class Solution {
    public long minMoves(int[] nums, int k) {
        int count = 0;
        for (int x : nums) count += x;
        // The one at position p has `seen` ones before it, so the other cells before it are zeros.
        int[] zeros = new int[count];
        int seen = 0;
        for (int p = 0; p < nums.length; p++) {
            if (nums[p] == 1) {
                zeros[seen] = p - seen;
                seen++;
            }
        }
        long best = Long.MAX_VALUE;
        for (int i = 0; i + k <= count; i++) {
            int level = zeros[i + k / 2]; // the middle one stays where it is
            long cost = 0;
            for (int j = i; j < i + k; j++) {
                int gap = Math.abs(zeros[j] - level); // swaps this one needs
                cost += gap;
            }
            best = Math.min(best, cost);
        }
        return best;
    }
}
