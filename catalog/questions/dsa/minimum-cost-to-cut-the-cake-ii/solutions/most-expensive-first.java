class Solution {
    public long minimumCost(int m, int n, int[] horizontalCut, int[] verticalCut) {
        int[] horizontal = horizontalCut.clone();
        int[] vertical = verticalCut.clone();
        Arrays.sort(horizontal);
        Arrays.sort(vertical);
        // The sort is smallest first, so walk both lists from the end.
        int i = horizontal.length - 1, j = vertical.length - 1;
        long hStrips = 1, vStrips = 1;
        long total = 0;
        while (i >= 0 || j >= 0) {
            long price, pieces;
            if (j < 0 || (i >= 0 && horizontal[i] >= vertical[j])) {
                // A horizontal line is cut once in every vertical strip.
                price = horizontal[i];
                pieces = vStrips;
                hStrips++;
                i--;
            } else {
                // A vertical line is cut once in every horizontal strip.
                price = vertical[j];
                pieces = hStrips;
                vStrips++;
                j--;
            }
            long cost = price * pieces;
            total += cost;
        }
        return total;
    }
}
