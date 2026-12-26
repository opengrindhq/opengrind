class Solution {
    // How far across, and how far up, from one point to another.
    private int[] step(int[] start, int[] end) {
        return new int[] {end[0] - start[0], end[1] - start[1]};
    }

    public boolean isBoomerang(int[][] points) {
        int[] first = points[0], second = points[1], third = points[2];
        int[] step2 = step(first, second), step3 = step(first, third);
        int across2 = step2[0], up2 = step2[1];
        int across3 = step3[0], up3 = step3[1];
        // Both steps run along one line exactly when these two match. No division, so a zero is fine.
        int product1 = across2 * up3;
        int product2 = across3 * up2;
        boolean straight = product1 == product2;
        return !straight;
    }
}
