class Solution {
    public int[] missingRolls(int[] rolls, int mean, int n) {
        int known = 0;
        for (int roll : rolls) known += roll;
        // The lost rolls must total this much for every roll together to average to mean.
        int needed = mean * (rolls.length + n) - known;
        if (needed < n || needed > 6 * n) return new int[0];
        int base = needed / n, extra = needed % n;
        int[] result = new int[n];
        for (int i = 0; i < n; i++) result[i] = i < extra ? base + 1 : base;
        return result;
    }
}
