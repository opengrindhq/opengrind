class Solution {
    public long[] fibonacciSeries(int n) {
        long[] result = new long[n];
        long a = 0, b = 1;
        for (int i = 0; i < n; i++) {
            result[i] = a;
            long next = a + b;
            a = b;
            b = next;
        }
        return result;
    }
}
