class Solution {
    public int maximumWhiteTiles(int[][] tiles, int carpetLen) {
        int[][] sorted = tiles.clone();
        Arrays.sort(sorted, (a, b) -> Integer.compare(a[0], b[0]));
        int n = sorted.length;
        long[] whole = new long[n + 1];
        for (int k = 0; k < n; k++) {
            whole[k + 1] = whole[k] + sorted[k][1] - sorted[k][0] + 1;
        }
        long best = 0;
        int reach = 0;
        for (int i = 0; i < n; i++) {
            long start = sorted[i][0];
            long end = start + carpetLen - 1;
            reach = Math.max(reach, i);
            while (reach < n && sorted[reach][1] <= end) reach++;
            long full = whole[reach] - whole[i]; // white tiles in the ranges covered from end to end
            long part = 0; // white tiles reached in the next range
            if (reach < n && sorted[reach][0] <= end) part = end - sorted[reach][0] + 1;
            long covered = full + part;
            best = Math.max(best, covered);
        }
        return (int) best;
    }
}
