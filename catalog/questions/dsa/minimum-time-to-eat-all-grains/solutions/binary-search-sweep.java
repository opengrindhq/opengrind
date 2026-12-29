class Solution {
    public int minTime(int[] hens, int[] grains) {
        Arrays.sort(hens);
        Arrays.sort(grains);
        int n = grains.length;

        // The first hen alone can walk to the first grain and then on to the last.
        long lo = 0;
        long hi = Math.abs((long) hens[0] - grains[0]) + grains[n - 1] - grains[0];
        while (lo < hi) {
            long mid = (lo + hi) / 2;
            int g = 0; // how many grains, from the left, are eaten in mid seconds
            for (int h : hens) {
                if (g == n) break;
                long x = grains[g]; // the leftmost uneaten grain
                long near = h - mid, far = h + mid;
                if (x < near) break; // every later hen is even further from it
                if (x > far) continue; // this hen can't help, but a later one may
                long reach;
                if (x >= h) {
                    reach = far;
                } else {
                    long d = h - x;
                    long leftFirst = mid - 2 * d; // seconds left once it is back home
                    long rightFirst = (mid - d) / 2; // each step out is walked back too
                    reach = h + Math.max(leftFirst, rightFirst);
                }
                while (g < n && grains[g] <= reach) g++;
            }
            if (g == n) {
                hi = mid; // more time works too; mid may still be the least
            } else {
                lo = mid + 1; // less time fails too
            }
        }
        return (int) lo;
    }
}
