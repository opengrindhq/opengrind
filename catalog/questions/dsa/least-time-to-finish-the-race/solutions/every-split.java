class Solution {
    public int leastFinishTime(int[][] tires, int changeTime, int numLaps) {
        final long LIMIT = 1_000_000_000L; // more than any answer: 1,000 first laps and 999 switches come to less than 200 million
        long inf = Long.MAX_VALUE / 4;
        // run[x]: the least time to run x laps in a row on one tire, with no switch.
        long[] run = new long[numLaps + 1];
        Arrays.fill(run, inf);
        for (int[] tire : tires) {
            long lap = tire[0], total = 0;
            for (int x = 1; x <= numLaps; x++) {
                total += lap;
                if (total > LIMIT) break;
                run[x] = Math.min(run[x], total);
                lap *= tire[1];
            }
        }
        long answer = finish(run, changeTime, numLaps);
        return (int) answer;
    }

    // The least time to finish the first `laps` laps, trying every length for the last run.
    private long finish(long[] run, int changeTime, int laps) {
        if (laps == 0) return 0;
        long best = Long.MAX_VALUE;
        for (int last = 1; last <= laps; last++) {
            int before = laps - last; // laps finished before the last run
            long earlier = finish(run, changeTime, before);
            // A switch is paid only when something came before the last run.
            long extra = before > 0 ? changeTime : 0;
            long time = earlier + extra + run[last];
            best = Math.min(best, time);
        }
        return best;
    }
}
