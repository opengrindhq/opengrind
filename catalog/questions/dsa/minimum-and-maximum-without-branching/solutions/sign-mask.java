class Solution {
    public int[] minMax(int a, int b) {
        int diff = a - b;
        // All ones (-1) when a is smaller, zero otherwise.
        int mask = diff >> 31;
        // The whole difference when a is smaller, zero otherwise.
        int fix = diff & mask;
        int low = b + fix;
        int high = a - fix;
        return new int[]{low, high};
    }
}
