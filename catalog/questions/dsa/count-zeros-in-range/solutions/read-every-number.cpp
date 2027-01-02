class Solution {
public:
    long long countZeros(long long n) {
        long long total = 0;
        for (long long x = 1; x <= n; x++) {
            long long rest = x;
            while (rest > 0) {
                if (rest % 10 == 0) {
                    total += 1;
                }
                rest /= 10;
            }
        }
        return total;
    }
};
