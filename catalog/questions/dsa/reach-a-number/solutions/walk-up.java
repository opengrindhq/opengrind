class Solution {
    public int reachNumber(int target) {
        long goal = Math.abs((long) target);
        long total = 0;
        int moves = 0;
        while (total < goal || (total - goal) % 2 != 0) {
            moves++;
            total += moves;
        }
        return moves;
    }
}
