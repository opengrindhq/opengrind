class Solution {
    public int kthNode(int[] values, int cycleStart, int steps) {
        int n = values.length;
        int loopLength = n - cycleStart;
        int stop = steps;
        while (stop >= n) {
            stop -= loopLength; // one lap less ends on the same node
        }
        return values[stop];
    }
}
