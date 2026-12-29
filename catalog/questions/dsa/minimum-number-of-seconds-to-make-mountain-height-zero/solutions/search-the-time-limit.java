class Solution {
    public long minNumberOfSeconds(int mountainHeight, int[] workerTimes) {
        int fastest = workerTimes[0];
        for (int time : workerTimes) {
            fastest = Math.min(fastest, time);
        }
        // The fastest worker clearing the whole mountain alone is always enough.
        long low = 0;
        long high = (long) fastest * mountainHeight * (mountainHeight + 1) / 2;
        while (low < high) {
            long mid = low + (high - low) / 2;
            long cleared = metresCleared(mid, mountainHeight, workerTimes);
            if (cleared >= mountainHeight) {
                high = mid;  // mid is enough, so every later second is too; mid may still be the least
            } else {
                low = mid + 1;  // mid is too early, so every earlier second is too
            }
        }
        return low;
    }

    // The metres the crew clears by then. Stops early once they cover the mountain.
    private long metresCleared(long seconds, int mountainHeight, int[] workerTimes) {
        long total = 0;
        for (int time : workerTimes) {
            total += mostMetres(seconds, time, mountainHeight);
            if (total >= mountainHeight) {
                break;
            }
        }
        return total;
    }

    // The largest block x with time * (1 + 2 + ... + x) <= seconds, capped at the mountain height.
    private long mostMetres(long seconds, int time, int mountainHeight) {
        long budget = seconds / time;
        if (budget >= (long) mountainHeight * (mountainHeight + 1) / 2) {
            return mountainHeight;
        }
        long x = (long) ((Math.sqrt(8.0 * budget + 1) - 1) / 2);
        while (x * (x + 1) / 2 > budget) {
            x--;
        }
        while ((x + 1) * (x + 2) / 2 <= budget) {
            x++;
        }
        return x;
    }
}
