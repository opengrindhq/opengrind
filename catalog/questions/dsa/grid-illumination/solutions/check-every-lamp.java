class Solution {
    private record Cell(long r, long c) {}

    public int[] gridIllumination(int n, int[][] lamps, int[][] queries) {
        Set<Cell> active = new HashSet<>();  // a set, so a lamp listed twice is one lamp
        for (int[] lamp : lamps) {
            active.add(new Cell(lamp[0], lamp[1]));
        }
        int[] answer = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            long r = queries[q][0], c = queries[q][1];
            int lit = 0;
            for (Cell lamp : active) {
                long lr = lamp.r(), lc = lamp.c();
                if (lr == r || lc == c || lr - lc == r - c || lr + lc == r + c) {
                    lit = 1;
                    break;
                }
            }
            answer[q] = lit;
            // Keep only the lamps more than one step away from the query cell.
            active.removeIf(lamp -> Math.abs(lamp.r() - r) <= 1 && Math.abs(lamp.c() - c) <= 1);
        }
        return answer;
    }
}
