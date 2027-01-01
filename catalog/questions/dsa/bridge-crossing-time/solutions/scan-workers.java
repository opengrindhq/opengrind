class Solution {
    public int findCrossingTime(int n, int k, int[][] time) {
        int[] sums = new int[k];  // a larger sum is a less efficient worker
        for (int i = 0; i < k; i++) sums[i] = time[i][0] + time[i][2];
        String[] bank = new String[k];
        Arrays.fill(bank, "left");
        long[] readyAt = new long[k];  // the minute each worker finishes its step
        long t = 0;
        int toPick = n, arrived = 0;
        while (true) {
            int w = -1;
            for (int i = 0; i < k; i++) {
                // Still busy, or no box left to fetch.
                if (readyAt[i] > t || (bank[i].equals("left") && toPick == 0)) continue;
                if (w == -1) {
                    w = i;
                } else if (!bank[i].equals(bank[w])) {
                    if (bank[i].equals("right")) w = i;  // the right bank goes first
                } else if (sums[i] >= sums[w]) {
                    w = i;  // a tie goes to the larger number
                }
            }
            if (w == -1) {
                // Nobody can cross yet, so wait for the next worker to finish a step.
                long next = -1;
                for (long minute : readyAt) {
                    if (minute > t && (next == -1 || minute < next)) next = minute;
                }
                t = next;
            } else if (bank[w].equals("right")) {
                t += time[w][2];
                arrived++;
                bank[w] = "left";
                readyAt[w] = t + time[w][3];
                if (arrived == n) return (int) t;
            } else {
                t += time[w][0];
                toPick--;
                bank[w] = "right";
                readyAt[w] = t + time[w][1];
            }
        }
    }
}
