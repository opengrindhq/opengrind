class Solution {
    public int movesToMakeZigzag(int[] nums) {
        int n = nums.length;
        int best = Integer.MAX_VALUE;
        for (int lowStart = 0; lowStart <= 1; lowStart++) {
            // Each pattern starts from a fresh copy, since the moves below change it.
            int[] heights = nums.clone();
            int total = 0;
            for (int i = lowStart; i < n; i += 2) {
                int smaller = Integer.MAX_VALUE;
                if (i > 0) smaller = Math.min(smaller, heights[i - 1]);
                if (i + 1 < n) smaller = Math.min(smaller, heights[i + 1]);
                while (smaller != Integer.MAX_VALUE && heights[i] >= smaller) {
                    heights[i]--;
                    total++;
                }
            }
            best = Math.min(best, total);
        }
        return best;
    }
}
