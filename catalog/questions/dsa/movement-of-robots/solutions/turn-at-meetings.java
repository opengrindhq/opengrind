class Solution {
    public int sumDistance(int[] nums, String s, int d) {
        final long MOD = 1000000007L;
        int n = nums.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(nums[a], nums[b]));
        double[] at = new double[n]; // where each robot is, from left to right
        int[] way = new int[n];
        for (int i = 0; i < n; i++) {
            at[i] = nums[order[i]];
            way[i] = s.charAt(order[i]) == 'R' ? 1 : -1;
        }
        double t = 0;
        while (t < d) {
            // Only neighbours that face each other can meet, and they close in at 2 units a second.
            double wait = d - t;
            for (int i = 0; i + 1 < n; i++) {
                if (way[i] > way[i + 1]) wait = Math.min(wait, (at[i + 1] - at[i]) / 2);
            }
            for (int i = 0; i < n; i++) at[i] += way[i] * wait;
            for (int i = 0; i + 1 < n; i++) {
                if (at[i] == at[i + 1]) {
                    way[i] = -1; // they met, so both turn around
                    way[i + 1] = 1;
                }
            }
            t += wait;
        }

        long total = 0;
        for (int i = 0; i + 1 < n; i++) {
            for (int j = i + 1; j < n; j++) {
                total = (total + (long) at[j] - (long) at[i]) % MOD;
            }
        }
        return (int) total;
    }
}
