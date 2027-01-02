class Solution {
    public String largestNumber(int[] cost, int target) {
        int[] most = new int[target + 1];
        Arrays.fill(most, -1);
        most[0] = 0;
        for (int t = 1; t <= target; t++) {
            int best = -1;
            for (int d = 1; d <= 9; d++) {
                int c = cost[d - 1];
                if (c <= t && most[t - c] >= 0) best = Math.max(best, most[t - c] + 1);
            }
            most[t] = best;
        }
        if (most[target] < 0) return "0";
        StringBuilder out = new StringBuilder();
        int left = target;
        while (left > 0) {
            for (int d = 9; d >= 1; d--) {
                int c = cost[d - 1];
                if (c <= left && most[left - c] >= 0 && most[left - c] == most[left] - 1) {
                    out.append((char) ('0' + d));
                    left -= c;
                    break;
                }
            }
        }
        return out.toString();
    }
}
