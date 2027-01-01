class Solution {
    public int countSmoothMultiples(int n, int d) {
        int[] primes = {2, 3, 5};
        int[] counts = new int[3];
        for (int i = 0; i < 3; i++) {
            while (d % primes[i] == 0) {
                d /= primes[i];
                counts[i]++;
            }
        }
        if (d != 1) return 0;
        long total = 0;
        for (long p2 = power(2, counts[0]); p2 <= n; p2 *= 2) {
            for (long p3 = p2 * power(3, counts[1]); p3 <= n; p3 *= 3) {
                for (long p5 = p3 * power(5, counts[2]); p5 <= n; p5 *= 5) {
                    total++;
                }
            }
        }
        return (int) total;
    }

    private static long power(long base, int e) {
        long r = 1;
        for (int i = 0; i < e; i++) r *= base;
        return r;
    }
}
