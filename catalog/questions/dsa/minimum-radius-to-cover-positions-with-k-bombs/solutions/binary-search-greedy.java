class Solution {
    public int minRadius(int[] positions, int k) {
        int[] pts = positions.clone();
        Arrays.sort(pts);
        int n = pts.length;
        long lo = 0, hi = (long) pts[n - 1] - pts[0];
        while (lo < hi) {
            long mid = (lo + hi) / 2;
            List<Long> bombs = placeBombs(pts, mid);
            if (bombs.size() <= k) hi = mid;  // mid works, so every bigger power does too; mid may still be the smallest
            else lo = mid + 1;                // mid is too small, so every smaller power is too
        }
        return (int) lo;
    }

    private List<Long> placeBombs(int[] pts, long r) {
        List<Long> bombs = new ArrayList<>();
        int i = 0, n = pts.length;
        while (i < n) {
            long bomb = pts[i] + r;  // as far right as a bomb can go and still hit the leftmost enemy left
            bombs.add(bomb);
            long reach = bomb + r;
            while (i < n && pts[i] <= reach) i++;
        }
        return bombs;
    }
}
