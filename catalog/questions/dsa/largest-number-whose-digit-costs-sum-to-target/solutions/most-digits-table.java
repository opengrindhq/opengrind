class Solution {
    public String largestNumber(int[] cost, int target) {
        int[] most = new int[target + 1];
        Arrays.fill(most, -1);
        most[0] = 0;
        for (int t = 1; t <= target; t++) {
            for (int d = 1; d <= 9; d++) {
                int c = cost[d - 1];
                if (c <= t && most[t - c] >= 0) most[t] = Math.max(most[t], most[t - c] + 1);
            }
        }
        if (most[target] < 0) return "0";
        StringBuilder out = new StringBuilder();
        int t = target;
        while (t > 0) {
            for (int d = 9; d >= 1; d--) {
                int c = cost[d - 1];
                if (c <= t && most[t - c] >= 0 && most[t - c] == most[t] - 1) {
                    out.append((char) ('0' + d));
                    t -= c;
                    break;
                }
            }
        }
        return out.toString();
    }
}
