class Solution {
    public int kthNode(int[] values, int cycleStart, int steps) {
        int n = values.length;
        if (steps < n) return values[steps]; // the walk ends before it follows the link back
        int loopLength = n - cycleStart;
        int past = steps - cycleStart; // steps taken after reaching the loop
        int offset = past % loopLength; // whole laps change nothing
        int stop = cycleStart + offset;
        return values[stop];
    }
}
