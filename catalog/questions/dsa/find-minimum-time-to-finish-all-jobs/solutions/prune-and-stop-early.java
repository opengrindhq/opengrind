import java.util.*;

class Solution {
    private int[] jobs;
    private long[] loads;
    private int k;
    private long best, lower;

    public int minimumTimeRequired(int[] jobs, int k) {
        int n = jobs.length;
        int[] ascending = jobs.clone();
        Arrays.sort(ascending);
        this.jobs = new int[n];
        long total = 0;
        for (int i = 0; i < n; i++) {
            this.jobs[i] = ascending[n - 1 - i];  // largest first
            total += jobs[i];
        }
        this.k = k;
        long share = (total + k - 1) / k;  // an equal share of all the work, rounded up
        lower = Math.max(this.jobs[0], share);  // no split can finish sooner than this
        loads = new long[k];
        best = total;  // one worker doing every job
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
            long load = loads[w];
            // Workers with the same total are interchangeable, so one try is enough.
            if (!tried.add(load)) continue;
            long newLoad = load + jobs[i];
            if (newLoad >= best) continue;
            loads[w] = newLoad;
            place(i + 1, Math.max(busiest, newLoad));
            loads[w] = load;
            if (best == lower) return;
        }
    }
}
