class Solution {
    public int minCpus(long[] starts, long duration) {
        long[] order = starts.clone();
        Arrays.sort(order);
        int n = order.length;
        long target = order[n - 1] + duration;

        long[] finish = new long[n];
        for (int cpus = 1; cpus <= n; cpus++) {
            long end = 0;
            for (int i = 0; i < n; i++) {
                long ready = order[i];
                int before = i - cpus; // the process whose CPU frees up first
                long free = before >= 0 ? finish[before] : 0;
                long begin = Math.max(ready, free);
                end = begin + duration;
                finish[i] = end;
                if (end > target) break; // nobody after this one ends any earlier
            }
            if (end <= target) return cpus;
        }
        return n;
    }
}
