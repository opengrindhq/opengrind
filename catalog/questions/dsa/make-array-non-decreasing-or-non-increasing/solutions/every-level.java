class Solution {
    public long minOperations(int[] nums) {
        int[] levels = Arrays.stream(nums).sorted().distinct().toArray();
        long up = cost(nums, levels);
        for (int i = 0, j = levels.length - 1; i < j; i++, j--) {
            int swap = levels[i];
            levels[i] = levels[j];
            levels[j] = swap;
        }
        long down = cost(nums, levels);
        return Math.min(up, down);
    }

    private long cost(int[] nums, int[] levels) {
        long[] best = new long[levels.length]; // best[j]: fewest moves so far, with no number past levels[j]
        for (int x : nums) {
            for (int j = 0; j < levels.length; j++) {
                long above = best[j];
                long moves = Math.abs(levels[j] - x);
                long ending = above + moves; // x ends exactly on this level
                best[j] = ending;
                if (j > 0 && best[j - 1] < ending) best[j] = best[j - 1]; // x ends on an earlier level
            }
        }
        return best[best.length - 1];
    }
}
