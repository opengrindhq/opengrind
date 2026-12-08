class Solution {
    public int countAttackingPairs(int n, int[] rows, int[] cols) {
        Map<Integer, Integer> byRow = new HashMap<>();
        Map<Integer, Integer> byCol = new HashMap<>();
        Map<Integer, Integer> byDiff = new HashMap<>();
        Map<Integer, Integer> bySum = new HashMap<>();
        for (int i = 0; i < rows.length; i++) {
            byRow.merge(rows[i], 1, Integer::sum);
            byCol.merge(cols[i], 1, Integer::sum);
            byDiff.merge(rows[i] - cols[i], 1, Integer::sum);
            bySum.merge(rows[i] + cols[i], 1, Integer::sum);
        }
        long total = pairs(byRow) + pairs(byCol) + pairs(byDiff) + pairs(bySum);
        return (int) (total % 1000000007L);
    }

    private long pairs(Map<Integer, Integer> counts) {
        long total = 0;
        for (int k : counts.values()) total += (long) k * (k - 1) / 2;
        return total;
    }
}
