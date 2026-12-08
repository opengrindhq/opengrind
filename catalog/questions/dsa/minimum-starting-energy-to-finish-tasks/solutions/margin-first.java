class Solution {
    public int minimumEffort(int[][] tasks) {
        int[][] order = tasks.clone();
        Arrays.sort(order, (a, b) -> Integer.compare(b[1] - b[0], a[1] - a[0]));
        long best = 0, spent = 0;
        for (int[] t : order) {
            best = Math.max(best, spent + t[1]);
            spent += t[0];
        }
        return (int) best;
    }
}
