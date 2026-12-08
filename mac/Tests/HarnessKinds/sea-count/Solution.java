class Solution {
    public int countShips(Sea sea, int[] topRight, int[] bottomLeft) {
        if (topRight[0] < bottomLeft[0] || topRight[1] < bottomLeft[1] || !sea.hasShips(topRight, bottomLeft)) return 0;
        if (topRight[0] == bottomLeft[0] && topRight[1] == bottomLeft[1]) return 1;
        int mx = (topRight[0] + bottomLeft[0]) / 2, my = (topRight[1] + bottomLeft[1]) / 2;
        return countShips(sea, new int[] {mx, my}, bottomLeft)
            + countShips(sea, topRight, new int[] {mx + 1, my + 1})
            + countShips(sea, new int[] {mx, topRight[1]}, new int[] {bottomLeft[0], my + 1})
            + countShips(sea, new int[] {topRight[0], my}, new int[] {mx + 1, bottomLeft[1]});
    }
}
