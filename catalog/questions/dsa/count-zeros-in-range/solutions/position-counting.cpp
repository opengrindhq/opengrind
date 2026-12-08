class Solution {
public:
    long long countZeros(long long n) {
        long long total = 0;
        for (long long p = 1; p <= n; p *= 10) {
            long long high = n / (p * 10);
            long long cur = (n / p) % 10;
            long long low = n % p;
            if (high > 0) {
                total += (high - 1) * p;
                total += (cur == 0) ? low + 1 : p;
            }
        }
        return total;
    }
};
