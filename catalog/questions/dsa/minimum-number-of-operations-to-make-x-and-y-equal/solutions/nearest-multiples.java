class Solution {
    public int minimumOperationsToMakeEqual(int x, int y) {
        return fewest(x, y, new HashMap<>());
    }

    private int fewest(int value, int y, Map<Integer, Integer> memo) {
        // Dividing never raises the value, so at or below y only adding 1 helps.
        if (value <= y) return y - value;
        if (memo.containsKey(value)) return memo.get(value);
        int best = value - y;
        for (int d : new int[]{11, 5}) {
            int low = value / d;
            for (int target : new int[]{low, low + 1}) {
                if (target == 0) continue;
                int steps = Math.abs(value - target * d) + 1;
                best = Math.min(best, steps + fewest(target, y, memo));
            }
        }
        memo.put(value, best);
        return best;
    }
}
