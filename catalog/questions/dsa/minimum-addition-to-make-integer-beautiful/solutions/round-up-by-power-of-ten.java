class Solution {
    public long makeIntegerBeautiful(long n, int target) {
        long p = 1;
        while (true) {
            // Smallest multiple of p that is at least n. When p is 1, that is n itself.
            long m = (n + p - 1) / p * p;
            String digits = Long.toString(m);
            int digitSum = 0;
            for (char d : digits.toCharArray()) digitSum += d - '0';
            if (digitSum <= target) return m - n;
            // Every number skipped on the way to the next m has a digit sum at least this big.
            p *= 10;
        }
    }
}
