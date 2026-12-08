class Solution {
    public int arrayNesting(int[] nums) {
        int n = nums.length;
        boolean[] passed = new boolean[n];
        int best = 0;
        for (int start = 0; start < n; start++) {
            if (passed[start]) continue;
            int size = 0;
            int x = start;
            while (!passed[x]) {
                passed[x] = true;
                size++;
                x = nums[x];
            }
            best = Math.max(best, size);
        }
        return best;
    }
}
