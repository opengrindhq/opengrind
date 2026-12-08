class Solution {
    public int smallestAdditionToPrime(int[] values) {
        long total = 0;
        for (int v : values) total += v;
        long gap = 0;
        while (!isPrime(total + gap)) gap++;
        return (int) gap;
    }

    private boolean isPrime(long x) {
        if (x < 2) return false;
        for (long d = 2; d * d <= x; d++) {
            if (x % d == 0) return false;
        }
        return true;
    }
}
