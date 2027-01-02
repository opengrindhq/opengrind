class Solution {
    public int[] countPairsByDistance(int n, int x, int y) {
        int[] counts = new int[n];
        for (int a = 1; a < n; a++) {
            for (int b = a + 1; b <= n; b++) {
                int walk = b - a;
                // The extra street can be crossed from either end.
                int aToX = Math.abs(a - x), yToB = Math.abs(y - b);
                int aToY = Math.abs(a - y), xToB = Math.abs(x - b);
                int xFirst = aToX + 1 + yToB;
                int yFirst = aToY + 1 + xToB;
                int steps = Math.min(walk, Math.min(xFirst, yFirst));
                // The pair counts twice, once for each order of the two houses.
                counts[steps - 1] += 2;
            }
        }
        return counts;
    }
}
