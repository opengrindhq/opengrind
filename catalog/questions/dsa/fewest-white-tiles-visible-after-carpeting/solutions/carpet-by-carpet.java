class Solution {
    public int minimumWhiteTiles(String floor, int numCarpets, int carpetLen) {
        int n = floor.length();
        // bare[i]: white tiles among the first i tiles, with no carpet down.
        int[] bare = new int[n + 1];
        for (int i = 1; i <= n; i++) bare[i] = bare[i - 1] + (floor.charAt(i - 1) == '1' ? 1 : 0);
        // best[i]: fewest visible white tiles among the first i tiles, with the carpets placed so far.
        int[] best = bare;
        for (int carpet = 1; carpet <= numCarpets; carpet++) {
            int[] next = new int[n + 1];
            for (int i = 1; i <= n; i++) {
                int tile = floor.charAt(i - 1) == '1' ? 1 : 0;
                int leave = next[i - 1] + tile;          // no carpet on the last of the i tiles
                int start = Math.max(0, i - carpetLen);  // a carpet ends on it: the tiles before the carpet
                int cover = best[start];
                int fewest = Math.min(leave, cover);
                next[i] = fewest;
            }
            best = next;
        }
        return best[n];
    }
}
