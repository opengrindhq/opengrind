class Solution {
    private final Map<Long, Long> memo = new HashMap<>();

    public long maxCoinValue(long coin) {
        memo.put(0L, 0L);
        return best(coin);
    }

    private long best(long v) {
        if (!memo.containsKey(v)) {
            long half = v / 2;
            long third = v / 3;
            long quarter = v / 4;
            long fromHalf = best(half);
            long fromThird = best(third);
            long fromQuarter = best(quarter);
            long exchanged = fromHalf + fromThird + fromQuarter;
            memo.put(v, Math.max(v, exchanged));
        }
        return memo.get(v);
    }
}
