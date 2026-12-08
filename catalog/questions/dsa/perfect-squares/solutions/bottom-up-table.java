class Solution {
    public int numSquares(int n) {
        List<Integer> squares = new ArrayList<>();
        for (int k = 1; k * k <= n; k++) squares.add(k * k);
        int[] best = new int[n + 1];
        for (int total = 1; total <= n; total++) {
            int fewest = total;  // all ones always works
            for (int s : squares) {
                if (s > total) break;
                fewest = Math.min(fewest, best[total - s] + 1);
            }
            best[total] = fewest;
        }
        return best[n];
    }
}
