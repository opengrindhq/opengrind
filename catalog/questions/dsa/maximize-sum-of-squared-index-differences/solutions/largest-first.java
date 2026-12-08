class Solution {
    public long maxSquaredIndexSum(int[] x) {
        Arrays.sort(x);
        long total = 0;
        for (int i = 0; i < x.length; i++) {
            long d = x[x.length - 1 - i] - i;
            total += d * d;
        }
        return total;
    }
}
