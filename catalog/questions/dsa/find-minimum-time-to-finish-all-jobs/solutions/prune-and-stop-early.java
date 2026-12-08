import java.util.*;

class Solution {
    private int[] jobs;
    private long[] loads;
    private int k;
    private long best, lower;

    public int minimumTimeRequired(int[] jobs, int k) {
        Arrays.sort(jobs);
        this.jobs = new int[jobs.length];
        for (int i = 0; i < jobs.length; i++) {
            this.jobs[i] = jobs[jobs.length - 1 - i];  // largest first
        }
        long total = 0;
        for (int job : jobs) total += job;
        this.k = k;
        this.loads = new long[k];
        this.best = total;
        this.lower = Math.max(this.jobs[0], (total + k - 1) / k);
        place(0, 0);
        return (int) best;
    }

    private void place(int i, long busiest) {
        if (busiest >= best) return;
        if (i == jobs.length) {
            best = busiest;
            return;
        }
        Set<Long> tried = new HashSet<>();
        for (int w = 0; w < k; w++) {
            // Workers with the same total are interchangeable, so one try is enough.
            if (!tried.add(loads[w])) continue;
            long newLoad = loads[w] + jobs[i];
            if (newLoad >= best) continue;
            loads[w] = newLoad;
            place(i + 1, Math.max(busiest, newLoad));
            loads[w] -= jobs[i];
            if (best == lower) return;
        }
    }
}
