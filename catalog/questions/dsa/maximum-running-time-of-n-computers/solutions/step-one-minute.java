class Solution {
    public long maxRunTime(int n, int[] batteries) {
        long best = 0; // the longest run known to work
        while (true) {
            long minutes = best + 1;
            // In a run of this length a battery can serve for at most the whole run.
            long usable = 0;
            for (int charge : batteries) usable += Math.min(charge, minutes);
            long needed = n * minutes;
            if (usable < needed) return best; // this run is too long, so every longer one is too
            best = minutes;
        }
    }
}
