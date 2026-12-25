class Solution {
    public int[] closestPrimes(int left, int right) {
        // isPrime[k] stays true until a smaller prime that divides k strikes it out.
        boolean[] isPrime = new boolean[right + 1];
        Arrays.fill(isPrime, true);
        isPrime[0] = false;
        isPrime[1] = false;
        for (long p = 2; p * p <= right; p++) {
            if (isPrime[(int) p]) {
                long square = p * p;
                for (long multiple = square; multiple <= right; multiple += p) {
                    isPrime[(int) multiple] = false;
                }
            }
        }
        // Only neighbouring primes can be closest. A strictly smaller gap replaces the best pair,
        // which keeps the first pair with that gap.
        int[] best = {-1, -1};
        int bestGap = -1;
        int previous = -1;
        for (int number = left; number <= right; number++) {
            if (!isPrime[number]) {
                continue;
            }
            if (previous != -1) {
                int gap = number - previous;
                if (bestGap == -1 || gap < bestGap) {
                    bestGap = gap;
                    best = new int[] {previous, number};
                }
            }
            previous = number;
        }
        return best;
    }
}
