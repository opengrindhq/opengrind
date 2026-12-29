class ConcertHall {
    private final long m;
    private final long[] nextFree;  // each row's empty seats run from nextFree[r] to the last seat

    public ConcertHall(int n, int m) {
        this.m = m;
        this.nextFree = new long[n];
    }

    public int[] gather(int k, int maxRow) {
        for (int r = 0; r <= maxRow; r++) {
            int seat = (int) nextFree[r];
            if (m - seat >= k) {
                nextFree[r] += k;
                return new int[] {r, seat};
            }
        }
        return new int[0];
    }

    public boolean scatter(int k, int maxRow) {
        long empty = 0;
        for (int r = 0; r <= maxRow; r++) empty += m - nextFree[r];
        if (empty < k) return false;
        long need = k;
        for (int r = 0; need > 0; r++) {
            long take = Math.min(need, m - nextFree[r]);
            nextFree[r] += take;
            need -= take;
        }
        return true;
    }
}
