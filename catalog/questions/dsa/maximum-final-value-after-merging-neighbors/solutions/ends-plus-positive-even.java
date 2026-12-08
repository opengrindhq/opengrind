class Solution {
    public int maxFinal(int[] values) {
        int n = values.length;
        int total = values[0] + values[n - 1];
        for (int i = 2; i < n - 2; i += 2) {
            total += Math.max(0, values[i]);
        }
        return total;
    }
}
