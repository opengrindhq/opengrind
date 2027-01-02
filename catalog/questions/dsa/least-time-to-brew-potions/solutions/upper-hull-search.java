import java.util.ArrayList;
import java.util.List;

class Solution {
    private List<long[]> upperHull(long[][] points) {
        List<long[]> hull = new ArrayList<>();
        for (long[] p : points) {
            while (hull.size() >= 2) {
                long[] prev = hull.get(hull.size() - 2), last = hull.get(hull.size() - 1);
                // Below 0: last is above the straight line from prev to p, so it stays.
                long turn = (last[0] - prev[0]) * (p[1] - prev[1]) - (last[1] - prev[1]) * (p[0] - prev[0]);
                if (turn < 0) break;
                hull.remove(hull.size() - 1);
            }
            hull.add(p);
        }
        return hull;
    }

    public long minTime(int[] skill, int[] mana) {
        int n = skill.length, m = mana.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + skill[i];
        // Wizard i is the point (prefix[i], prefix[i + 1]). Only points on the upper hull can give the largest gap.
        long[][] points = new long[n][];
        for (int i = 0; i < n; i++) points[i] = new long[] {prefix[i], prefix[i + 1]};
        List<long[]> hull = upperHull(points);
        long total = 0;
        for (int j = 0; j + 1 < m; j++) {
            long a = mana[j], b = mana[j + 1];
            // Along the hull, a * y - b * x rises while a step gains more than it costs, then falls.
            int lo = 0, hi = hull.size() - 1;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                long gain = a * (hull.get(mid + 1)[1] - hull.get(mid)[1]);
                long cost = b * (hull.get(mid + 1)[0] - hull.get(mid)[0]);
                if (gain <= cost) hi = mid;
                else lo = mid + 1;
            }
            long gap = a * hull.get(lo)[1] - b * hull.get(lo)[0];
            total += gap;
        }
        long lastPotion = prefix[n] * mana[m - 1];
        return total + lastPotion;
    }
}
