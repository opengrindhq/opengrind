class Solution {
    private long[][] options(int x) {
        return new long[][]{{0, 0}, {-x, 1}, {x, 1}};
    }

    public int minMoves(int[] a) {
        long[][] prev = options(a[0]);
        for (int i = 1; i < a.length; i++) {
            List<long[]> cur = new ArrayList<>();
            for (long[] opt : options(a[i])) {
                long cheapest = -1;
                for (long[] p : prev) {
                    if (p[0] < opt[0] && (cheapest < 0 || p[1] < cheapest)) cheapest = p[1];
                }
                if (cheapest >= 0) cur.add(new long[]{opt[0], cheapest + opt[1]});
            }
            if (cur.isEmpty()) return -1;
            prev = cur.toArray(new long[0][]);
        }
        long best = Long.MAX_VALUE;
        for (long[] p : prev) best = Math.min(best, p[1]);
        return (int) best;
    }
}
