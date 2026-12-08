class Solution {
    public long minNumberOfSeconds(int mountainHeight, int[] workerTimes) {
        int fastest = workerTimes[0];
        for (int time : workerTimes) {
            fastest = Math.min(fastest, time);
        }
        long low = 0;
        long high = (long) fastest * mountainHeight * (mountainHeight + 1) / 2;
        while (low < high) {
            long mid = low + (high - low) / 2;
            if (canFinish(mid, mountainHeight, workerTimes)) {
                high = mid;
            } else {
                low = mid + 1;
            }
        }
        return low;
    }

    private boolean canFinish(long seconds, int mountainHeight, int[] workerTimes) {
        long cleared = 0;
        for (int time : workerTimes) {
            cleared += mostMetres(seconds, time, mountainHeight);
            if (cleared >= mountainHeight) {
                return true;
            }
        }
        return false;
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
