class Solution {
    public int findMinFibonacciNumbers(int k) {
        long[] fibs = new long[60];
        fibs[0] = 1;
        fibs[1] = 2;
        int len = 2;
        while (fibs[len - 1] <= k) {
            fibs[len] = fibs[len - 1] + fibs[len - 2];
            len++;
        }
        int count = 0;
        int i = len - 1;
        long rest = k;
        while (rest > 0) {
            // The list is in order, so the index only ever moves down while the leftover shrinks.
            while (fibs[i] > rest) i--;
            long taken = fibs[i];
            rest -= taken;
            count++;
        }
        return count;
    }
}
