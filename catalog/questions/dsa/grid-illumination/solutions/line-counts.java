class Solution {
    // A cell's row and column packed into one long, so no two cells share a key.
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
            long lampR = lamp[0], lampC = lamp[1];
            if (lit.add(key(lampR, lampC))) {  // a lamp listed twice is still one lamp
                bump(rows, lampR, 1);
                bump(cols, lampC, 1);
                bump(diagonals, lampR - lampC, 1);
                bump(anti, lampR + lampC, 1);
            }
        }
        int[] answer = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            long r = queries[q][0], c = queries[q][1];
            long diagonal = r - c, antiDiagonal = r + c;
            int inRow = countOf(rows, r), inCol = countOf(cols, c);  // lamps on, for each line through the cell
            int inDiagonal = countOf(diagonals, diagonal), inAnti = countOf(anti, antiDiagonal);
            boolean illuminated = inRow > 0 || inCol > 0 || inDiagonal > 0 || inAnti > 0;
            answer[q] = illuminated ? 1 : 0;
            for (long dr = -1; dr <= 1; dr++) {
                for (long dc = -1; dc <= 1; dc++) {
                    long lampR = r + dr, lampC = c + dc;
                    if (lit.remove(key(lampR, lampC))) {
                        bump(rows, lampR, -1);
                        bump(cols, lampC, -1);
                        bump(diagonals, lampR - lampC, -1);
                        bump(anti, lampR + lampC, -1);
                    }
                }
            }
        }
        return answer;
    }
}
