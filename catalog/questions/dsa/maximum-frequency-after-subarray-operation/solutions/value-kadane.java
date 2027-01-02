class Solution {
    public int maxFrequency(int[] nums, int k) {
        int total = 0;
        boolean[] present = new boolean[101];
        for (int a : nums) {
            present[a] = true;
            if (a == k) total++;
        }
        int bestGain = 0;
        for (int v = 1; v <= 100; v++) {
            if (!present[v] || v == k) continue;
            // Score +1 for each copy of v, -1 for each copy of k, and find the best run.
            int current = 0;
            for (int i = 0; i < nums.length; i++) {
                int a = nums[i];
                if (a == v) {
                    current++;
                    bestGain = Math.max(bestGain, current);
                } else if (a == k && current > 0) {
                    current--;
                }
            }
        }
        return total + bestGain;
    }
}
