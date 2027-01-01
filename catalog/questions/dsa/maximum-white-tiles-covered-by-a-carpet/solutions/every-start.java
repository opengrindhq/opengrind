class Solution {
    public int maximumWhiteTiles(int[][] tiles, int carpetLen) {
        long best = 0;
        for (int[] first : tiles) {
            long start = first[0];
            long end = start + carpetLen - 1;
            long covered = 0;
            for (int[] range : tiles) {
                long lo = range[0], hi = range[1];
                if (hi < start || lo > end) continue;
                covered += Math.min(hi, end) - Math.max(lo, start) + 1;
            }
            best = Math.max(best, covered);
        }
        return (int) best;
    }
}
