class Solution {
    public int mirrorReflection(int p, int q) {
        // Let the beam run straight on through copies of the room, one trip across at a time, until it lands on a corner.
        int across = 1;
        int height = q;
        while (height % p != 0) {
            across += 1;
            height = across * q;
        }
        int up = height / p;
        boolean east = across % 2 == 1;
        boolean north = up % 2 == 1;
        if (east && north) return 1;
        if (east) return 0;
        return 2;
    }
}
