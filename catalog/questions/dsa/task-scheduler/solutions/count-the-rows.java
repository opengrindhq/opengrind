class Solution {
    public int leastInterval(char[] tasks, int n) {
        int[] counts = new int[26];
        for (char t : tasks) {
            counts[t - 'A']++;
        }
        int most = 0;
        for (int c : counts) {
            most = Math.max(most, c);
        }
        // Letters that tie for the most jobs all need an interval in the last row.
        int tied = 0;
        for (int c : counts) {
            if (c == most) {
                tied++;
            }
        }
        return Math.max(tasks.length, (most - 1) * (n + 1) + tied);
    }
}
