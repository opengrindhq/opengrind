class Solution {
    public int minOperations(int n) {
        int moves = 0;
        for (int i = 0; i < n; i++) {
            int box = 2 * i + 1;
            // Every box ends on n, so a box above n gives away its excess, one unit per move.
            int excess = Math.max(0, box - n);
            moves += excess;
        }
        return moves;
    }
}
