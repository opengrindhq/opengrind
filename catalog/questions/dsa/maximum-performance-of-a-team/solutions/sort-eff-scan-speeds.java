import java.util.Arrays;

class Solution {
    public int maxPerformance(int n, int[] speed, int[] efficiency, int k) {
        int[][] workers = new int[n][2];
        for (int i = 0; i < n; i++) {
            workers[i][0] = efficiency[i];
            workers[i][1] = speed[i];
        }
        Arrays.sort(workers, (a, b) -> Integer.compare(b[0], a[0]));

        long best = 0;
        int[] seenSpeeds = new int[n];
        int seen = 0;

        for (int[] w : workers) {
            int eff = w[0];
            int spd = w[1];

            seenSpeeds[seen] = spd;
            seen++;
            // Sort every speed seen so far again, only to find the k largest.
            int[] ranked = Arrays.copyOf(seenSpeeds, seen);
            Arrays.sort(ranked);  // smallest first, so the k largest are at the end
            long speedSum = 0;
            for (int j = seen - 1; j >= 0 && j >= seen - k; j--) {
                speedSum += ranked[j];
            }
            long performance = speedSum * eff;
            best = Math.max(best, performance);
        }

        return (int) (best % 1000000007L);
    }
}
