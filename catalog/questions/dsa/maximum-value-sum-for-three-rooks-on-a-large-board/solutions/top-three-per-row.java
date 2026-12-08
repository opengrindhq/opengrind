class Solution {
    public long maximumValueSum(int[][] board) {
        int m = board.length, n = board[0].length;
        List<long[]> cands = new ArrayList<>();
        for (int r = 0; r < m; r++) {
            Integer[] cols = new Integer[n];
            for (int c = 0; c < n; c++) cols[c] = c;
            final int row = r;
            Arrays.sort(cols, (a, b) -> Integer.compare(board[row][b], board[row][a]));
            for (int k = 0; k < 3; k++) cands.add(new long[] {board[r][cols[k]], r, cols[k]});
        }
        cands.sort((a, b) -> Long.compare(b[0], a[0]));
        int L = cands.size();
        long best = 0;
        boolean found = false;
        for (int i = 0; i < L; i++) {
            long vi = cands.get(i)[0];
            int ri = (int) cands.get(i)[1], ci = (int) cands.get(i)[2];
            if (found && 3 * vi <= best) break;
            for (int j = i + 1; j < L; j++) {
                long vj = cands.get(j)[0];
                int rj = (int) cands.get(j)[1], cj = (int) cands.get(j)[2];
                if (found && vi + 2 * vj <= best) break;
                if (rj == ri || cj == ci) continue;
                for (int k = j + 1; k < L; k++) {
                    long vk = cands.get(k)[0];
                    int rk = (int) cands.get(k)[1], ck = (int) cands.get(k)[2];
                    if (rk == ri || rk == rj || ck == ci || ck == cj) continue;
                    long total = vi + vj + vk;
                    if (!found || total > best) {
                        best = total;
                        found = true;
                    }
                    break;
                }
            }
        }
        return best;
    }
}
