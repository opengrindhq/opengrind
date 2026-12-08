class Solution {
    public long minimumCost(int m, int n, int[] horizontalCut, int[] verticalCut) {
        int[] horizontal = horizontalCut.clone();
        int[] vertical = verticalCut.clone();
        Arrays.sort(horizontal);
        Arrays.sort(vertical);
        // Walk both lists from the largest price down.
        int i = horizontal.length - 1, j = vertical.length - 1;
        long hStrips = 1, vStrips = 1;
        long total = 0;
        while (i >= 0 || j >= 0) {
            if (j < 0 || (i >= 0 && horizontal[i] >= vertical[j])) {
                total += horizontal[i] * vStrips;
                hStrips++;
                i--;
            } else {
                total += vertical[j] * hStrips;
                vStrips++;
                j--;
            }
        }
        return total;
    }
}
