class Solution {
    public int maxResources(int[] starts, int[] ends, int[] counts) {
        int n = starts.length;
        int[][] events = new int[2 * n][];
        for (int i = 0; i < n; i++) {
            events[2 * i] = new int[]{starts[i], 1, counts[i]};
            events[2 * i + 1] = new int[]{ends[i], 0, -counts[i]};
        }
        // By time; at a shared time an end (0) comes before a start (1).
        Arrays.sort(events, (a, b) -> {
            if (a[0] != b[0]) return Integer.compare(a[0], b[0]);
            if (a[1] != b[1]) return Integer.compare(a[1], b[1]);
            return Integer.compare(a[2], b[2]);
        });
        int current = 0, best = 0;
        for (int[] event : events) {
            int delta = event[2];
            current += delta;
            best = Math.max(best, current);
        }
        return best;
    }
}
