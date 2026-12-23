class Solution {
    public int integerBreak(int n) {
        // best[m] is the largest product when m is cut at least once. A 1 can't be cut, so best[1] stays 0.
        int[] best = new int[n + 1];
        for (int m = 2; m <= n; m++) {
            int[] products = new int[m - 1];
            for (int first = 1; first < m; first++) {
                int rest = m - first;
                int restMost = Math.max(rest, best[rest]);  // keep the rest whole, or cut it at its best
                products[first - 1] = first * restMost;
            }
            best[m] = Arrays.stream(products).max().getAsInt();
        }
        return best[n];
    }
}
