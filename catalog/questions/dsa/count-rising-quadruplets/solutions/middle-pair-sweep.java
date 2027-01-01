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
            int third = nums[k];
            if (k >= 1) {
                // Position k is no longer after the third position, so its value leaves the counts.
                for (int u = 0; u < third; u++) above[u]--;
            }
            if (k < 2) continue;
            long smallerBefore = 0;
            for (int j = 0; j < k; j++) {
                int second = nums[j];
                if (second > third) {
                    long biggerAfter = above[second];
                    long groups = smallerBefore * biggerAfter;
                    total += groups;
                } else {
                    smallerBefore++;
                }
            }
        }
        return total;
    }
}
