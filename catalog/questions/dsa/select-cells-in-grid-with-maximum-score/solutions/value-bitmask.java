class Solution {
    public int maxScore(int[][] grid) {
        int rows = grid.length;
        // rowsWith.get(v) lists the rows that hold value v, for values up to 100.
        List<List<Integer>> rowsWith = new ArrayList<>();
        for (int v = 0; v <= 100; v++) {
            rowsWith.add(new ArrayList<>());
        }
        for (int r = 0; r < rows; r++) {
            Set<Integer> seen = new HashSet<>();
            for (int x : grid[r]) {
                seen.add(x);
            }
            for (int v : seen) {
                rowsWith.get(v).add(r);
            }
        }
        int full = 1 << rows;
        // best[mask] is the highest score using exactly the rows in mask, or -1 if none is possible.
        int[] best = new int[full];
        Arrays.fill(best, -1);
        best[0] = 0;
        for (int v = 1; v <= 100; v++) {
            if (rowsWith.get(v).isEmpty()) {
                continue;
            }
            int[] old = best.clone(); // the entries before v, so v is never added twice
            for (int r : rowsWith.get(v)) {
                int bit = 1 << r;
                for (int mask = 0; mask < full; mask++) {
                    if ((mask & bit) != 0 || old[mask] < 0) {
                        continue;
                    }
                    int nxt = mask | bit;
                    int before = best[nxt];
                    int total = old[mask] + v;
                    int kept = Math.max(before, total);
                    best[nxt] = kept;
                }
            }
        }
        int answer = 0;
        for (int x : best) {
            answer = Math.max(answer, x);
        }
        return answer;
    }
}
