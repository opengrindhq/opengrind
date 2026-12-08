class Solution {
    public long maxCoinValue(long coin) {
        return best(coin, new HashMap<>());
    }

    private long best(long v, Map<Long, Long> memo) {
        if (v == 0) return 0;
        Long cached = memo.get(v);
        if (cached != null) return cached;
        long result = Math.max(v, best(v / 2, memo) + best(v / 3, memo) + best(v / 4, memo));
        memo.put(v, result);
        return result;
    }
}
