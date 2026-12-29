class Solution {
    private static final int[][] DIRECTIONS = {{-1, -1}, {-1, 0}, {-1, 1}, {0, -1}, {0, 1}, {1, -1}, {1, 0}, {1, 1}};

    // The smallest number from 2 up that divides value. A prime has only itself.
    private int smallestDivisor(int value) {
        for (int d = 2; d * d <= value; d++)
            if (value % d == 0) return d;
        return value;
    }

    public int mostCommonPrime(int[][] mat) {
        int rows = mat.length, cols = mat[0].length;
        Map<Integer, Integer> counts = new HashMap<>();
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                for (int[] direction : DIRECTIONS) {
                    int dr = direction[0], dc = direction[1];
                    // A single digit is never above 10, so the first number to test has two digits.
                    int value = mat[r][c], y = r + dr, x = c + dc;
                    while (y >= 0 && y < rows && x >= 0 && x < cols) {
                        value = value * 10 + mat[y][x];
                        int divisor = smallestDivisor(value);
                        if (divisor == value) {
                            int times = counts.getOrDefault(value, 0) + 1;
                            counts.put(value, times);
                        }
                        y += dr;
                        x += dc;
                    }
                }
        // The most appearances first, then the larger prime.
        int best = -1, bestTimes = 0;
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int prime = entry.getKey(), times = entry.getValue();
            if (times > bestTimes || (times == bestTimes && prime > best)) {
                best = prime;
                bestTimes = times;
            }
        }
        return best;
    }
}
