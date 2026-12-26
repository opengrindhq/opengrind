class Solution {
    private boolean isPrime(int n) {
        if (n < 2) {
            return false;
        }
        for (int d = 2; d * d <= n; d++) {
            int remainder = n % d;
            if (remainder == 0) {
                return false;
            }
        }
        return true;
    }

    public int[] closestPrimes(int left, int right) {
        int[] best = {-1, -1};
        int bestGap = -1;
        int previous = -1;
        for (int number = left; number <= right; number++) {
            if (!isPrime(number)) {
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
