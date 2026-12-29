class ConcertHall {
    private final long m;
    private final int size;
    private int firstOpen = 0;
    private final long[] nextFree;  // each row's empty seats run from nextFree[r] to the last seat
    private final long[] best;      // the longest empty run in one row, over a range of rows
    private final long[] total;     // the empty seats over a range of rows

    public ConcertHall(int n, int m) {
        this.m = m;
        int s = 1;
        while (s < n) s *= 2;
        this.size = s;
        this.nextFree = new long[n];
        this.best = new long[2 * s];
        this.total = new long[2 * s];
        for (int r = 0; r < n; r++) {
            best[s + r] = m;
            total[s + r] = m;
        }
        for (int i = s - 1; i >= 1; i--) pull(i);
    }

    public int[] gather(int k, int maxRow) {
        int r = firstFit(1, 0, size - 1, k, maxRow);
        if (r == -1) return new int[0];
        int seat = (int) nextFree[r];
        nextFree[r] += k;
        setRow(r);
        return new int[] {r, seat};
    }

    public boolean scatter(int k, int maxRow) {
        if (emptyUpTo(maxRow) < k) return false;
        long need = k;
        while (need > 0) {
            while (nextFree[firstOpen] == m) firstOpen++;
            long take = Math.min(need, m - nextFree[firstOpen]);
            nextFree[firstOpen] += take;
            need -= take;
            setRow(firstOpen);
        }
        return true;
    }

    private void pull(int i) {
        best[i] = Math.max(best[2 * i], best[2 * i + 1]);
        total[i] = total[2 * i] + total[2 * i + 1];
    }

    private void setRow(int r) {
        int i = size + r;
        best[i] = total[i] = m - nextFree[r];
        for (i /= 2; i >= 1; i /= 2) pull(i);
    }

    // The smallest row in lo..hi, at most limit, with k empty seats in a run. Returns -1 if there is none.
    private int firstFit(int node, int lo, int hi, long k, int limit) {
        long longest = best[node];
        if (lo > limit || longest < k) return -1;
        if (lo == hi) return lo;
        int mid = (lo + hi) / 2;
        int found = firstFit(2 * node, lo, mid, k, limit);
        if (found == -1) found = firstFit(2 * node + 1, mid + 1, hi, k, limit);
        return found;
    }

    // The empty seats in rows 0 to limit.
    private long emptyUpTo(int limit) {
        int lo = size, hi = size + limit + 1;
        long sum = 0;
        while (lo < hi) {
            if ((lo & 1) == 1) sum += total[lo++];
            if ((hi & 1) == 1) sum += total[--hi];
            lo >>= 1;
            hi >>= 1;
        }
        return sum;
    }
}
