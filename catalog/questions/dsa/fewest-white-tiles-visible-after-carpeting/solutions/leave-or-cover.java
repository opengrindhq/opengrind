class Solution {
    private String floor;
    private int carpetLen;
    private int[] bare;

    public int minimumWhiteTiles(String floor, int numCarpets, int carpetLen) {
        int n = floor.length();
        this.floor = floor;
        this.carpetLen = carpetLen;
        // bare[i]: white tiles among the first i tiles, with no carpet down.
        bare = new int[n + 1];
        for (int i = 1; i <= n; i++) bare[i] = bare[i - 1] + (floor.charAt(i - 1) == '1' ? 1 : 0);
        return fewest(n, numCarpets);
    }

    // Fewest visible white tiles among the first i tiles, with this many carpets for them.
    private int fewest(int i, int carpets) {
        if (carpets * carpetLen >= i) return 0;  // enough carpet to cover them all
        if (carpets == 0) return bare[i];
        int tile = floor.charAt(i - 1) == '1' ? 1 : 0;
        int cut = 1;  // no carpet on the last tile
        int leave = fewest(i - cut, carpets) + tile;
        cut = carpetLen;  // a carpet ends on the last tile
        int cover = fewest(i - cut, carpets - 1);
        int result = Math.min(leave, cover);
        return result;
    }
}
