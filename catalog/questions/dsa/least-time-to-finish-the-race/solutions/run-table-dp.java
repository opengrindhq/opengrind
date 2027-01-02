class Solution {
    public int leastFinishTime(int[][] tires, int changeTime, int numLaps) {
        // After a run's first lap, a lap that costs more than a switch plus the cheapest first lap is never worth running.
        long cheapest = Long.MAX_VALUE;
        for (int[] tire : tires) cheapest = Math.min(cheapest, tire[0]);
        long cap = changeTime + cheapest;
        long inf = Long.MAX_VALUE / 4;
        // run[x]: the least time to run x laps in a row on one tire, with no switch.
        long[] run = new long[numLaps + 1];
        Arrays.fill(run, inf);
        for (int[] tire : tires) {
            long lap = tire[0], total = 0;
            for (int x = 1; x <= numLaps; x++) {
                if (x > 1) {
                    lap *= tire[1];
                    if (lap > cap) break;
                }
                total += lap;
                run[x] = Math.min(run[x], total);
            }
        }
        // best[i]: the least time to finish the first i laps.
        long[] best = new long[numLaps + 1];
        Arrays.fill(best, inf);
        best[0] = 0;
        for (int i = 1; i <= numLaps; i++) {
            for (int last = 1; last <= i; last++) {
                int before = i - last; // laps finished before the last run
                // Every run after the first starts with a switch.
                long extra = before > 0 ? changeTime : 0;
                long time = best[before] + extra + run[last];
                best[i] = Math.min(best[i], time);
            }
        }
        return (int) best[numLaps];
    }
}
