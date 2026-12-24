class Solution {
    public int numSquares(int n) {
        int result = fewest(n);
        return result;
    }

    // Fewest squares that add up to exactly `rest`.
    private int fewest(int rest) {
        if (rest == 0) {
            return 0;
        }
        int best = rest;  // all ones always works
        for (int k = (int) Math.sqrt(rest); k > 0; k--) {
            int square = k * k;
            int left = rest - square;
            int after = fewest(left);  // squares still needed after this one
            int count = after + 1;
            best = Math.min(best, count);
        }
        return best;
    }
}
