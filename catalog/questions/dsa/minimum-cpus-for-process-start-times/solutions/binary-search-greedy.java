class Solution {
    public int minCpus(long[] starts, long duration) {
        long[] order = starts.clone();
        Arrays.sort(order);
        int n = order.length;
        long target = order[n - 1] + duration;

        int lo = 1, hi = n; // with n CPUs nobody waits
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            long[] finish = finishTimes(order, mid, duration);
            long last = finish[n - 1]; // the last in line is the last to finish
            if (last <= target) {
                hi = mid; // more CPUs work too; mid may still be the fewest
            } else {
                lo = mid + 1; // fewer CPUs fail too
            }
        }
        return lo;
    }

    private long[] finishTimes(long[] order, int cpus, long duration) {
        long[] finish = new long[order.length];
        for (int i = 0; i < order.length; i++) {
            long ready = order[i];
            int before = i - cpus; // the process whose CPU frees up first
            long free = before >= 0 ? finish[before] : 0;
            long begin = Math.max(ready, free);
            finish[i] = begin + duration;
        }
        return finish;
    }
}
