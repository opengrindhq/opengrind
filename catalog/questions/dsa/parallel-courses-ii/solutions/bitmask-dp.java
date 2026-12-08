class Solution {
    public int minNumberOfSemesters(int n, int[][] relations, int k) {
        int[] need = new int[n];
        for (int[] r : relations) need[r[1] - 1] |= 1 << (r[0] - 1);
        int full = (1 << n) - 1;
        int unreached = n + 1;
        int[] best = new int[1 << n];
        Arrays.fill(best, unreached);
        best[0] = 0;
        for (int done = 0; done < (1 << n); done++) {
            if (best[done] == unreached) continue;
            int open = 0;
            for (int c = 0; c < n; c++) {
                if (((done >> c) & 1) == 0 && (need[c] & done) == need[c]) open |= 1 << c;
            }
            int take = Math.min(k, Integer.bitCount(open));
            for (int pick = open; pick > 0; pick = (pick - 1) & open) {
                if (Integer.bitCount(pick) != take) continue;
                int after = done | pick;
                best[after] = Math.min(best[after], best[done] + 1);
            }
        }
        return best[full];
    }
}
