class Solution {
    public int minTime(int[] hens, int[] grains) {
        Arrays.sort(hens);
        Arrays.sort(grains);
        long lo = 0, hi = 2000000000L;
        while (lo < hi) {
            long mid = (lo + hi) / 2;
            if (canFinish(hens, grains, mid)) hi = mid; else lo = mid + 1;
        }
        return (int) lo;
    }

    private boolean canFinish(int[] hens, int[] grains, long t) {
        int g = 0;
        for (int pos : hens) {
            if (g == grains.length) break;
            long h = pos;
            long x = grains[g];
            if (x < h - t) return false;
            long reach;
            if (x >= h) {
                if (x - h > t) continue;
                reach = h + t;
            } else {
                long d = h - x;
                reach = h + Math.max(t - 2 * d, (t - d) / 2);
            }
            while (g < grains.length && grains[g] <= reach) g++;
        }
        return g == grains.length;
    }
}
