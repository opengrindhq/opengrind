class Solution {
    public int countShips(Sea sea, int[] topRight, int[] bottomLeft) {
        return countIn(sea, topRight[0], topRight[1], bottomLeft[0], bottomLeft[1]);
    }

    // The rectangle with corners (x1, y1) and (x2, y2), both included.
    private int countIn(Sea sea, int x2, int y2, int x1, int y1) {
        if (x1 > x2 || y1 > y2) return 0;
        if (!sea.hasShips(new int[] {x2, y2}, new int[] {x1, y1})) return 0;
        if (x1 == x2 && y1 == y2) return 1;
        int mx = (x1 + x2) / 2;
        int my = (y1 + y2) / 2;
        return countIn(sea, mx, my, x1, y1)
            + countIn(sea, x2, my, mx + 1, y1)
            + countIn(sea, mx, y2, x1, my + 1)
            + countIn(sea, x2, y2, mx + 1, my + 1);
    }
}
