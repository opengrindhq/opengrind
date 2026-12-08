class Solution {
    public int maxFreeTime(int eventTime, int[] startTime, int[] endTime) {
        int n = startTime.length;
        long[] length = new long[n];
        for (int i = 0; i < n; i++) length[i] = endTime[i] - startTime[i];
        long[] freeTime = new long[n + 1];
        freeTime[0] = startTime[0];
        for (int j = 1; j < n; j++) freeTime[j] = startTime[j] - endTime[j - 1];
        freeTime[n] = eventTime - endTime[n - 1];
        long best = 0;
        for (long f : freeTime) best = Math.max(best, f);
        Integer[] bySize = new Integer[n + 1];
        for (int j = 0; j <= n; j++) bySize[j] = j;
        Arrays.sort(bySize, (a, b) -> Long.compare(freeTime[b], freeTime[a]));
        for (int i = 0; i < n; i++) {
            best = Math.max(best, freeTime[i] + freeTime[i + 1]);
            long merged = freeTime[i] + freeTime[i + 1] + length[i];
            // The two largest stretches that are not beside meeting i.
            int first = -1, next = -1;
            for (int j : bySize) {
                if (j == i || j == i + 1) continue;
                if (first < 0) {
                    first = j;
                } else {
                    next = j;
                    break;
                }
            }
            if (first < 0 || freeTime[first] < length[i]) continue;
            long top = freeTime[first];
            long second = next < 0 ? 0 : freeTime[next];
            if (second >= length[i]) {
                best = Math.max(best, Math.max(merged, top));
            } else {
                best = Math.max(best, Math.max(merged, Math.max(second, top - length[i])));
            }
        }
        return (int) best;
    }
}
