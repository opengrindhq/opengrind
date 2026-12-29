class Solution {
    public int minimumEffort(int[][] tasks) {
        // A task's margin is the energy it needs but doesn't spend. The widest margin goes first,
        // while the least has been spent.
        int[][] order = tasks.clone();
        Arrays.sort(order, (a, b) -> Integer.compare(b[1] - b[0], a[1] - a[0]));
        long best = 0, spent = 0;
        for (int[] t : order) {
            int actual = t[0], minimum = t[1];
            long need = spent + minimum;
            best = Math.max(best, need);
            spent += actual;
        }
        return (int) best;
    }
}
