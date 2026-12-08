class Solution {
    private long target;
    private Map<String, Long> memo = new HashMap<>();

    public int waysToReachStair(int k) {
        target = k;
        memo.clear();
        return (int) ways(1, 0, false);
    }

    private long ways(long stair, int jump, boolean afterDown) {
        if (stair > target + 1) return 0;  // from above target + 1, no step down chain can come back
        String key = stair + ":" + jump + ":" + afterDown;
        Long found = memo.get(key);
        if (found != null) return found;
        long total = stair == target ? 1 : 0;
        total += ways(stair + (1L << jump), jump + 1, false);
        if (stair > 0 && !afterDown) total += ways(stair - 1, jump, true);
        memo.put(key, total);
        return total;
    }
}
