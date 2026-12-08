class Solution {
    public int mostCommonPrime(int[][] mat) {
        int rows = mat.length, cols = mat[0].length;
        Map<Long, Integer> counts = new HashMap<>();
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                for (int dr = -1; dr <= 1; dr++)
                    for (int dc = -1; dc <= 1; dc++) {
                        if (dr == 0 && dc == 0) continue;
                        long value = 0;
                        int y = r, x = c;
                        while (y >= 0 && y < rows && x >= 0 && x < cols) {
                            value = value * 10 + mat[y][x];
                            y += dr;
                            x += dc;
                            boolean prime = value > 10;
                            for (long d = 2; prime && d * d <= value; d++)
                                if (value % d == 0) prime = false;
                            if (prime) counts.merge(value, 1, Integer::sum);
                        }
                    }
        long best = -1;
        int bestCount = 0;
        for (Map.Entry<Long, Integer> e : counts.entrySet()) {
            long p = e.getKey();
            int k = e.getValue();
            if (k > bestCount || (k == bestCount && p > best)) {
                best = p;
                bestCount = k;
            }
        }
        return (int) best;
    }
}
