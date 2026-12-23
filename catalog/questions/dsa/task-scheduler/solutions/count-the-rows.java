class Solution {
    public int leastInterval(char[] tasks, int n) {
        int[] counts = new int[26];
        for (char t : tasks) {
            counts[t - 'A']++;
        }
        int most = 0;
        for (int count : counts) {
            most = Math.max(most, count);
        }
        // Every job of the busiest letter but its last starts a full row: the job, then n intervals of waiting.
        int rows = most - 1;
        int width = n + 1;
        // Letters that tie for the most jobs all need an interval in the last row.
        int tied = 0;
        for (int count : counts) {
            if (count == most) {
                tied++;
            }
        }
        int frame = rows * width + tied;
        // The other letters fill the waits. If they don't all fit, the rows grow and nothing is idle.
        int intervals = Math.max(tasks.length, frame);
        return intervals;
    }
}
