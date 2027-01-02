class Solution {
    public int countAttackingPairs(int n, int[] rows, int[] cols) {
        Map<Integer, Integer> rowCounts = new HashMap<>();
        Map<Integer, Integer> colCounts = new HashMap<>();
        Map<Integer, Integer> diagonalCounts = new HashMap<>();
        Map<Integer, Integer> antiCounts = new HashMap<>();
        for (int i = 0; i < rows.length; i++) {
            int r = rows[i], c = cols[i];
            int diagonal = r - c, anti = r + c;
            rowCounts.merge(r, 1, Integer::sum);
            colCounts.merge(c, 1, Integer::sum);
            diagonalCounts.merge(diagonal, 1, Integer::sum);
            antiCounts.merge(anti, 1, Integer::sum);
        }
        List<Map<Integer, Integer>> groups = List.of(rowCounts, colCounts, diagonalCounts, antiCounts);
        long total = 0;
        for (int g = 0; g < groups.size(); g++) {
            long pairs = 0;
            for (long k : groups.get(g).values()) pairs += k * (k - 1) / 2;
            total += pairs;
        }
        return (int) (total % 1000000007L);
    }
}
