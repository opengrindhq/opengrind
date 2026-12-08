class Solution {
    public long maxTotalReward(int[] durations, int[] deadlines) {
        int[] sorted = durations.clone();
        Arrays.sort(sorted);
        long total = 0;
        for (int d : deadlines) total += d;
        long elapsed = 0;
        for (int d : sorted) {
            elapsed += d;
            total -= elapsed;
        }
        return total;
    }
}
