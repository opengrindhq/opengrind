class Solution {
    public int maxFinal(int[] values) {
        int n = values.length;
        if (n == 1) return values[0];
        int best = Integer.MIN_VALUE;
        for (int taken = 1; taken < n - 1; taken++) {
            int joined = values[taken - 1] + values[taken + 1];
            int[] shorter = new int[n - 2];
            System.arraycopy(values, 0, shorter, 0, taken - 1);
            shorter[taken - 1] = joined;
            System.arraycopy(values, taken + 2, shorter, taken, n - taken - 2);
            int result = maxFinal(shorter);
            best = Math.max(best, result);
        }
        return best;
    }
}
