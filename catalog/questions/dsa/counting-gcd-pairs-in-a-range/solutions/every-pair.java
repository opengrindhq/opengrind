class Solution {
    public long countGcdPairs(int low, int high, int g) {
        long total = 0;
        for (int x = low; x <= high; x++) {
            for (int y = low; y <= high; y++) {
                int divisor = gcd(x, y);
                if (divisor == g) total++;
            }
        }
        return total;
    }

    private int gcd(int a, int b) {
        while (b != 0) {
            int rest = a % b;
            a = b;
            b = rest;
        }
        return a;
    }
}
