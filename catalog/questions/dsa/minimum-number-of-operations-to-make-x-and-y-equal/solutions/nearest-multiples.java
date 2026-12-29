class Solution {
    public int minimumOperationsToMakeEqual(int x, int y) {
        return fewest(x, y, new HashMap<>());
    }

    private int fewest(int value, int y, Map<Integer, Integer> memo) {
        // Dividing never raises the value, so at or below y only adding 1 helps.
        if (value <= y) return y - value;
        if (memo.containsKey(value)) return memo.get(value);
        int walk = value - y;
        int best = walk;
        for (int d : new int[]{11, 5}) {
            int low = value / d;
            for (int target : new int[]{low, low + 1}) {
                if (target == 0) continue;
                int multiple = target * d;
                int steps = Math.abs(value - multiple);
                int reach = steps + 1; // walk to the multiple, then divide
                int after = fewest(target, y, memo);
                int total = reach + after;
                best = Math.min(best, total);
            }
        }
        memo.put(value, best);
        return best;
    }
}
