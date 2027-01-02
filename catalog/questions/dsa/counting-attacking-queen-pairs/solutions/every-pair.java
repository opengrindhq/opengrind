class Solution {
    public int countAttackingPairs(int n, int[] rows, int[] cols) {
        long total = 0;
        int m = rows.length;
        for (int i = 0; i < m - 1; i++) {
            for (int j = i + 1; j < m; j++) {
                int down = Math.abs(rows[i] - rows[j]);
                int across = Math.abs(cols[i] - cols[j]);
                if (down == 0 || across == 0 || down == across) total++;
            }
        }
        return (int) (total % 1000000007L);
    }
}
