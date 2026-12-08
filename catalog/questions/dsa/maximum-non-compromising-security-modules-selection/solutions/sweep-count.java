class Solution {
    public int maxSelectedModules(int[] capacities, int[] thresholds) {
        int n = capacities.length;
        int[][] events = new int[2 * n][];
        for (int i = 0; i < n; i++) {
            events[i] = new int[]{thresholds[i], 1};
            events[n + i] = new int[]{capacities[i], -1};
        }
        Arrays.sort(events, (a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        int open = 0, best = 0;
        for (int[] ev : events) {
            open += ev[1];
            best = Math.max(best, open);
        }
        return best;
    }
}
