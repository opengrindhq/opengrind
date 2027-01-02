class Solution {
    public long maxSquaredIndexSum(int[] x) {
        Arrays.sort(x);
        long total = 0;
        for (int i = 0; i < x.length; i++) {
            long gap = x[x.length - 1 - i] - i;
            total += gap * gap;
        }
        return total;
    }
}
