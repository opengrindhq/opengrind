import java.util.Arrays;
import java.util.PriorityQueue;

class Solution {
    public int maxPerformance(int n, int[] speed, int[] efficiency, int k) {
        int[][] workers = new int[n][2];
        for (int i = 0; i < n; i++) {
            workers[i][0] = efficiency[i];
            workers[i][1] = speed[i];
        }
        Arrays.sort(workers, (a, b) -> Integer.compare(b[0], a[0]));

        PriorityQueue<Integer> heap = new PriorityQueue<>();
        long speedSum = 0;
        long best = 0;

        for (int[] w : workers) {
            int eff = w[0];
            int spd = w[1];

            heap.add(spd);
            speedSum += spd;
            if (heap.size() > k) {
                // The slowest leaves. k others at least as fast are held, and they stay allowed.
                int dropped = heap.poll();
                speedSum -= dropped;
            }

            // Everyone held has an efficiency of at least eff.
            long performance = speedSum * eff;
            best = Math.max(best, performance);
        }

        return (int) (best % 1000000007L);
    }
}
