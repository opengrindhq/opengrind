class Solution {
    public int findMinMoves(int[] machines) {
        long total = 0;
        for (int count : machines) total += count;
        int n = machines.length;
        if (total % n != 0) return -1;
        long share = total / n;
        long best = 0, flow = 0;
        for (int count : machines) {
            long surplus = count - share; // what this machine must lose; negative when it needs dresses
            // Net dresses that must cross the gap to the right of this machine; negative means leftward.
            flow += surplus;
            long crossing = Math.abs(flow);
            best = Math.max(best, Math.max(crossing, surplus));
        }
        return (int) best;
    }
}
