class Solution {
    private static final long NEG = -1000000000000000L;
    private long[] t;
    private long[] d;
    private int size;

    private void build(int p) {
        while (p > 1) {
            p >>= 1;
            t[p] = Math.max(t[2 * p], t[2 * p + 1]) + d[p];
        }
    }

    private void addRange(int lo, int hi, long v) {
        int l = lo + size, r = hi + size + 1;
        int l0 = l, r0 = r - 1;
        while (l < r) {
            if ((l & 1) == 1) { t[l] += v; d[l] += v; l++; }
            if ((r & 1) == 1) { r--; t[r] += v; d[r] += v; }
            l >>= 1;
            r >>= 1;
        }
        build(l0);
        build(r0);
    }

    public int[] findSubarray(int[] arr) {
        int n = arr.length;
        size = 1;
        while (size < n) size *= 2;
        t = new long[2 * size];
        Arrays.fill(t, NEG);
        d = new long[2 * size];
        Deque<long[]> maxS = new ArrayDeque<>();
        Deque<long[]> minS = new ArrayDeque<>();
        for (int r = 0; r < n; r++) {
            long v = arr[r];
            t[size + r] = r;
            build(size + r);
            int end = r - 1, start = r;
            while (!maxS.isEmpty() && maxS.peek()[0] < v) {
                long[] top = maxS.pop();
                addRange((int) top[1], end, v - top[0]);
                end = (int) top[1] - 1;
                start = (int) top[1];
            }
            maxS.push(new long[]{v, start});
            end = r - 1;
            start = r;
            while (!minS.isEmpty() && minS.peek()[0] > v) {
                long[] top = minS.pop();
                addRange((int) top[1], end, top[0] - v);
                end = (int) top[1] - 1;
                start = (int) top[1];
            }
            minS.push(new long[]{v, start});
            if (t[1] > r + 1) {
                long mx = v, mn = v;
                for (int l = r; l >= 0; l--) {
                    mx = Math.max(mx, arr[l]);
                    mn = Math.min(mn, arr[l]);
                    if (mx - mn > r - l + 1) return new int[]{l + 1, r + 1};
                }
            }
        }
        return new int[]{-1, -1};
    }
}
