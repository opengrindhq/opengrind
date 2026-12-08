class Solution {
    public int kthNode(int[] values, int cycleStart, int steps) {
        int n = values.length;
        if (steps < n) return values[steps];
        return values[cycleStart + (steps - cycleStart) % (n - cycleStart)];
    }
}
