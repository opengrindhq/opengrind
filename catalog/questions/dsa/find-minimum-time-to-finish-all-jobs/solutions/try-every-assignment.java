class Solution {
    private int[] jobs;
    private long[] loads;
    private long best;

    public int minimumTimeRequired(int[] jobs, int k) {
        this.jobs = jobs;
        loads = new long[k];
        best = 0;
        for (int job : jobs) best += job;
        place(0);
        return (int) best;
    }

    private void place(int i) {
        if (i == jobs.length) {
            long busiest = 0;
            for (long load : loads) busiest = Math.max(busiest, load);
            best = Math.min(best, busiest);
            return;
        }
        for (int w = 0; w < loads.length; w++) {
            loads[w] += jobs[i];
            place(i + 1);
            loads[w] -= jobs[i];
        }
    }
}
