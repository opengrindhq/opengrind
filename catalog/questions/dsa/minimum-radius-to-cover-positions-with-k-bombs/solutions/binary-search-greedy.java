class Solution {
    public int minRadius(int[] positions, int k) {
        int[] pts = positions.clone();
        Arrays.sort(pts);
        int n = pts.length;
        long lo = 0, hi = (long) pts[n - 1] - pts[0];
        while (lo < hi) {
            long mid = (lo + hi) / 2;
            if (bombsNeeded(pts, mid) <= k) hi = mid;
            else lo = mid + 1;
        }
        return (int) lo;
    }

    private int bombsNeeded(int[] pts, long r) {
        int count = 0, i = 0, n = pts.length;
        while (i < n) {
            count++;
            long reach = pts[i] + 2 * r;
            while (i < n && pts[i] <= reach) i++;
        }
        return count;
    }
}
