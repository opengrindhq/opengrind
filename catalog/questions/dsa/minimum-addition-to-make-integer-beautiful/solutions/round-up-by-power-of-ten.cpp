using namespace std;

class Solution {
public:
    long long makeIntegerBeautiful(long long n, int target) {
        for (long long p = 1;; p *= 10) {
            // Smallest multiple of p that is at least n.
            long long m = (n + p - 1) / p * p;
            long long digits = 0;
            for (long long v = m; v > 0; v /= 10) digits += v % 10;
            if (digits <= target) return m - n;
        }
    }
};
