class Solution {
    public int numSquares(int n) {
        List<Integer> squares = new ArrayList<>();
        for (int k = 1; k * k <= n; k++) squares.add(k * k);
        int[] best = new int[n + 1];
        for (int total = 1; total <= n; total++) {
            int smallest = total;  // the fewest squares any box we look back at needs
            for (int square : squares) {
                if (square > total) break;
                int left = total - square;
                smallest = Math.min(smallest, best[left]);
            }
            int fewest = smallest + 1;  // one more for the square taken away
            best[total] = fewest;
        }
        return best[n];
    }
}
