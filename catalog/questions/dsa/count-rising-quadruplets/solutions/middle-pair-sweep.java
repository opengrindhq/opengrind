class Solution {
    public long countRisingQuadruplets(int[] nums) {
        int n = nums.length;
        // above[u]: how many values above u still sit after the current position.
        long[] above = new long[n + 1];
        int[] still = new int[n + 1];
        Arrays.fill(still, 1);
        still[0] = 0;
        still[nums[0]] = 0;
        long run = 0;
        for (int u = n; u >= 0; u--) {
            above[u] = run;
            run += still[u];
        }
        long total = 0;
        for (int k = 0; k < n; k++) {
            int v = nums[k];
            if (k >= 1) {
                for (int u = 0; u < v; u++) above[u]--;
            }
            if (k < 2) continue;
            long smallerBefore = 0;
            for (int j = 0; j < k; j++) {
                if (nums[j] > v) {
                    total += smallerBefore * above[nums[j]];
                } else {
                    smallerBefore++;
                }
            }
        }
        return total;
    }
}
