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

        PriorityQueue<Integer> minHeap = new PriorityQueue<>();
        long speedSum = 0;
        long best = 0;

        for (int[] w : workers) {
            int eff = w[0];
            int spd = w[1];

            minHeap.add(spd);
            speedSum += spd;
            if (minHeap.size() > k) {
                speedSum -= minHeap.poll();
            }

            best = Math.max(best, speedSum * eff);
        }

        return (int) (best % 1000000007L);
    }
}
