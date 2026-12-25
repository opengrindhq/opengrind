class Solution {
    private static final int[][] SERVINGS = {{4, 0}, {3, 1}, {2, 2}, {1, 3}};  // units of A and of B

    public double soupServings(int n) {
        int units = (n + 24) / 25;  // the volume in units of 25 ml, rounded up
        Map<Long, Double> memo = new HashMap<>();
        double answer = prob(units, units, memo);
        return answer;
    }

    private double prob(int a, int b, Map<Long, Double> memo) {
        if (a == 0 && b == 0) return 0.5;  // both empty at the same time: half a win for A
        if (a == 0) return 1.0;
        if (b == 0) return 0.0;
        long key = ((long) a << 32) | b;
        if (memo.containsKey(key)) return memo.get(key);
        double total = 0;
        for (int[] serving : SERVINGS) {
            int leftA = Math.max(a - serving[0], 0);  // a serving takes what is left, never more
            int leftB = Math.max(b - serving[1], 0);
            double chance = prob(leftA, leftB, memo);
            total += chance;
        }
        double value = 0.25 * total;  // each serving is picked with chance one quarter
        memo.put(key, value);
        return value;
    }
}
