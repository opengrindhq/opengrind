class Solution {
    public int minimumWhiteTiles(String floor, int numCarpets, int carpetLen) {
        int n = floor.length();
        // best[i]: fewest visible white tiles among the first i tiles, with the carpets placed so far.
        int[] best = new int[n + 1];
        for (int i = 0; i < n; i++) best[i + 1] = best[i] + (floor.charAt(i) == '1' ? 1 : 0);
        for (int c = 0; c < numCarpets; c++) {
            int[] next = new int[n + 1];
            for (int i = 1; i <= n; i++) {
                int white = floor.charAt(i - 1) == '1' ? 1 : 0;
                next[i] = Math.min(next[i - 1] + white, best[Math.max(0, i - carpetLen)]);
            }
            best = next;
        }
        return best[n];
    }
}
