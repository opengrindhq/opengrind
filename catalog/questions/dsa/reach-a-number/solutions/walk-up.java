class Solution {
    public int reachNumber(int target) {
        long goal = Math.abs((long) target);
        long total = 0;
        int moves = 0;
        long gap = -goal;
        while (gap < 0 || gap % 2 != 0) {
            moves++;
            total += moves;
            gap = total - goal;
        }
        return moves;
    }
}
