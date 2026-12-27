import java.util.ArrayList;
import java.util.List;

class Solution {
    public int kCenters(int[][] dist, int k) {
        int n = dist.length;
        int best = Integer.MAX_VALUE;
        for (int mask = 1; mask < (1 << n); mask++) {  // each bit of mask says whether one city has a server
            List<Integer> servers = new ArrayList<>();
            for (int s = 0; s < n; s++) {
                if ((mask >> s & 1) == 1) servers.add(s);
            }
            if (servers.size() != k) continue;
            int[] nearest = new int[n];
            int worst = 0;
            for (int city = 0; city < n; city++) {
                nearest[city] = Integer.MAX_VALUE;
                for (int s : servers) nearest[city] = Math.min(nearest[city], dist[city][s]);
                worst = Math.max(worst, nearest[city]);
            }
            best = Math.min(best, worst);
        }
        return best;
    }
}
