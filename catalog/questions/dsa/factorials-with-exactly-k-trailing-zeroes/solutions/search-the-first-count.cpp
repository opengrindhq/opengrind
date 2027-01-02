using namespace std;

class Solution {
public:
    int preimageSizeFZF(int k) {
        auto trailingZeroes = [](long long x) {
            long long total = 0;
            while (x > 0) {
                x /= 5;  // multiples of 5, then of 25, then of 125
                total += x;
            }
            return total;
        };
        long long lo = 0, hi = 5LL * k;
        while (lo < hi) {
            long long mid = (lo + hi) / 2;
            long long zeroes = trailingZeroes(mid);
            if (zeroes < k) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return trailingZeroes(lo) == k ? 5 : 0;
    }
};
