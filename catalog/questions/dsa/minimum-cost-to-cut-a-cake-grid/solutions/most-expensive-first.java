class Solution {
    public int minimumCost(int m, int n, int[] horizontalCut, int[] verticalCut) {
        int[] horizontal = horizontalCut.clone();
        int[] vertical = verticalCut.clone();
        Arrays.sort(horizontal);
        Arrays.sort(vertical);
        int i = horizontal.length - 1;
        int j = vertical.length - 1;
        long rows = 1;
        long cols = 1;
        long total = 0;
        while (i >= 0 || j >= 0) {
            if (j < 0 || (i >= 0 && horizontal[i] >= vertical[j])) {
                total += (long) horizontal[i] * cols;
                rows++;
                i--;
            } else {
                total += (long) vertical[j] * rows;
                cols++;
                j--;
            }
        }
        return (int) total;
    }
}
