class Solution {
    // Rows, columns and diagonals are packed into one long key, so no two cells share a key.
    private static long key(long r, long c) {
        return r * 3_000_000_000L + c;
    }

    private static void bump(Map<Long, Integer> counts, long line, int delta) {
        counts.merge(line, delta, Integer::sum);
    }

    private static int countOf(Map<Long, Integer> counts, long line) {
        return counts.getOrDefault(line, 0);
    }

    public int[] gridIllumination(int n, int[][] lamps, int[][] queries) {
        Set<Long> lit = new HashSet<>();
        Map<Long, Integer> rows = new HashMap<>();
        Map<Long, Integer> cols = new HashMap<>();
        Map<Long, Integer> diagonals = new HashMap<>();
        Map<Long, Integer> anti = new HashMap<>();
        for (int[] lamp : lamps) {
            long r = lamp[0], c = lamp[1];
            if (lit.add(key(r, c))) {  // a lamp listed twice is still one lamp
                bump(rows, r, 1);
                bump(cols, c, 1);
                bump(diagonals, r - c, 1);
                bump(anti, r + c, 1);
            }
        }
        int[] answer = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            long r = queries[q][0], c = queries[q][1];
            boolean illuminated = countOf(rows, r) > 0 || countOf(cols, c) > 0
                    || countOf(diagonals, r - c) > 0 || countOf(anti, r + c) > 0;
            answer[q] = illuminated ? 1 : 0;
            for (long dr = -1; dr <= 1; dr++) {
                for (long dc = -1; dc <= 1; dc++) {
                    long nr = r + dr, nc = c + dc;
                    if (lit.remove(key(nr, nc))) {
                        bump(rows, nr, -1);
                        bump(cols, nc, -1);
                        bump(diagonals, nr - nc, -1);
                        bump(anti, nr + nc, -1);
                    }
                }
            }
        }
        return answer;
    }
}
