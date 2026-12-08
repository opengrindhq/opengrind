class Solution {
    public int leastFinishTime(int[][] tires, int changeTime, int numLaps) {
        // A lap after the first of a run that costs more than a change plus the cheapest first lap is never worth running.
        long cap = Long.MAX_VALUE;
        for (int[] tire : tires) cap = Math.min(cap, tire[0]);
        cap += changeTime;
        long inf = Long.MAX_VALUE / 4;
        // run[x]: the least time to run x laps in a row on one tire, with no change.
        long[] run = new long[numLaps + 1];
        Arrays.fill(run, inf);
        for (int[] tire : tires) {
            long lap = tire[0], total = 0;
            for (int x = 1; x <= numLaps; x++) {
                if (x > 1 && lap > cap) break;
                total += lap;
                run[x] = Math.min(run[x], total);
                lap *= tire[1];
            }
        }
        // best[i]: the least time to finish the first i laps, ending a run exactly there.
        long[] best = new long[numLaps + 1];
        Arrays.fill(best, inf);
        best[0] = 0;
        for (int i = 1; i <= numLaps; i++) {
            for (int x = 1; x <= i; x++) {
                // Every run after the first starts with a change.
                long extra = i > x ? changeTime : 0;
                best[i] = Math.min(best[i], best[i - x] + extra + run[x]);
            }
        }
        return (int) best[numLaps];
    }
}
