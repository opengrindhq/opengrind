class Solution {
    public long repairCars(int[] ranks, int cars) {
        // Try every minute in turn, counting the cars that could be finished by then.
        long minutes = 0;
        while (true) {
            // A rank-r mechanic finishes n cars in r * n * n minutes, so n is at most the root of minutes / r.
            long done = 0;
            for (int rank : ranks) done += (long) Math.sqrt((double) (minutes / rank));
            if (done >= cars) return minutes;
            minutes++;
        }
    }
}
