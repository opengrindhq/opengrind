class Solution {
    public int findMinMoves(int[] machines) {
        long total = 0;
        for (int m : machines) total += m;
        int n = machines.length;
        if (total % n != 0) return -1;
        long average = total / n;
        long best = 0, flow = 0;
        for (int m : machines) {
            long surplus = m - average;
            // Net dresses that must cross the gap to the right of this machine.
            flow += surplus;
            best = Math.max(best, Math.max(Math.abs(flow), surplus));
        }
        return (int) best;
    }
}
