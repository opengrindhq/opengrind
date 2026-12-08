class Solution {
    public int minimumDifference(int[] nums, int k) {
        int best = Integer.MAX_VALUE;
        int[] ors = new int[0];  // distinct ORs of the parts ending here, shortest part first
        for (int x : nums) {
            int[] next = new int[ors.length + 1];
            int size = 0;
            next[size++] = x;
            for (int v : ors) {
                int w = v | x;
                if (w != next[size - 1]) {
                    next[size++] = w;
                }
            }
            ors = java.util.Arrays.copyOf(next, size);
            for (int w : ors) {
                best = Math.min(best, Math.abs(k - w));
            }
        }
        return best;
    }
}
