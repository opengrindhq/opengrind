class Solution {
    public int kthNode(int[] values, int cycleStart, int steps) {
        int last = values.length - 1;
        int node = 0;
        for (int taken = 1; taken <= steps; taken++) {
            // The last node's link leads back to the start of the loop.
            node = node == last ? cycleStart : node + 1;
        }
        return values[node];
    }
}
