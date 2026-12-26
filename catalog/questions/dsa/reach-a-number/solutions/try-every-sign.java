class Solution {
    public int reachNumber(int target) {
        int moves = 1;
        while (true) {
            int[] route = new int[moves];
            // Each bit of the pattern is one move's direction: 0 is right, 1 is left.
            for (long pattern = 0; pattern < (1L << moves); pattern++) {
                long spot = 0;
                for (int i = 0; i < moves; i++) {
                    boolean left = ((pattern >> (moves - 1 - i)) & 1) == 1;
                    route[i] = left ? -(i + 1) : i + 1;
                    spot += route[i];
                }
                if (spot == target) return moves;
            }
            moves++;
        }
    }
}
