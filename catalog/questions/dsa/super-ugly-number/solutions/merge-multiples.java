class Solution {
    public int nthSuperUglyNumber(int n, int[] primes) {
        long[] ugly = new long[n];
        ugly[0] = 1;
        int size = 1;
        int[] pointer = new int[primes.length];
        PriorityQueue<long[]> heap = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        for (int j = 0; j < primes.length; j++) heap.add(new long[]{primes[j], j});
        while (size < n) {
            long value = heap.peek()[0];
            ugly[size++] = value;
            // Several primes can reach the same value; each of them moves on, so the value is listed once.
            while (!heap.isEmpty() && heap.peek()[0] == value) {
                int j = (int) heap.poll()[1];
                pointer[j]++;
                long product = ugly[pointer[j]] * primes[j];
                heap.add(new long[]{product, j});
            }
        }
        return (int) ugly[n - 1];
    }
}
