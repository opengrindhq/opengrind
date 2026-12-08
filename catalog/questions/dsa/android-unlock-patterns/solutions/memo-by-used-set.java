class Solution {
    private int[][] middle = new int[10][10];
    private Map<Long, long[]> memo = new HashMap<>();

    public int countPatterns(int m, int n) {
        // middle[a][b]: the dot a line from a to b passes over, or 0 when it passes over none.
        for (int a = 1; a <= 9; a++) {
            for (int b = 1; b <= 9; b++) {
                int ra = (a - 1) / 3, ca = (a - 1) % 3;
                int rb = (b - 1) / 3, cb = (b - 1) % 3;
                if (a != b && (ra + rb) % 2 == 0 && (ca + cb) % 2 == 0) {
                    middle[a][b] = (ra + rb) / 2 * 3 + (ca + cb) / 2 + 1;
                }
            }
        }
        long total = 0;
        for (int length = m; length <= n; length++) {
            for (int start = 1; start <= 9; start++) {
                total += ways(1 << start, start)[length - 1];
            }
        }
        return (int) total;
    }

    // counts[t]: how many ways there are to add exactly t more dots after cur.
    private long[] ways(int used, int cur) {
        long key = used * 10L + cur;
        if (memo.containsKey(key)) return memo.get(key);
        long[] counts = new long[10];
        counts[0] = 1;
        for (int nxt = 1; nxt <= 9; nxt++) {
            if ((used >> nxt & 1) == 1) continue;
            int mid = middle[cur][nxt];
            if (mid != 0 && (used >> mid & 1) == 0) continue;
            long[] after = ways(used | 1 << nxt, nxt);
            for (int t = 0; t < 9; t++) counts[t + 1] += after[t];
        }
        memo.put(key, counts);
        return counts;
    }
}
