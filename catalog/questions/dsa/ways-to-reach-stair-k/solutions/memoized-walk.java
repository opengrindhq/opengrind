class Solution {
    private long target;
    private long highest;  // above this stair, Alice can never come back down to k
    private Map<String, Long> memo = new HashMap<>();

    public int waysToReachStair(int k) {
        target = k;
        highest = target + 1;
        memo.clear();
        return (int) ways(1, 0, false);
    }

    private long ways(long stair, int jump, boolean afterDown) {
        if (stair > highest) return 0;
        String state = stair + ":" + jump + ":" + afterDown;
        Long found = memo.get(state);
        if (found != null) return found;
        long here = stair == target ? 1 : 0;
        long move = 1L << jump;
        long landing = stair + move;
        long byJump = ways(landing, jump + 1, false);
        long byDown = 0;
        if (stair > 0 && !afterDown) {
            move = -1;
            byDown = ways(stair + move, jump, true);
        }
        long total = here + byJump + byDown;
        memo.put(state, total);
        return total;
    }
}
