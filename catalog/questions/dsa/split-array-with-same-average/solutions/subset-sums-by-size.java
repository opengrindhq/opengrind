class Solution {
    public boolean splitArraySameAverage(int[] nums) {
        int n = nums.length;
        int half = n / 2;
        int total = 0;
        for (int x : nums) total += x;
        // reach[k][s] is true when some k of the numbers add up to s.
        boolean[][] reach = new boolean[half + 1][total + 1];
        reach[0][0] = true;
        for (int i = 0; i < n; i++) {
            int x = nums[i];
            for (int k = Math.min(i + 1, half); k >= 1; k--) {
                for (int s = total; s >= x; s--) {
                    if (reach[k - 1][s - x]) reach[k][s] = true;
                }
            }
        }
        // The group of k numbers must total k * total / n exactly.
        for (int k = 1; k <= half; k++) {
            int needed = total * k;
            int remainder = needed % n;
            if (remainder == 0) {
                int target = needed / n;
                if (reach[k][target]) return true;
            }
        }
        return false;
    }
}
