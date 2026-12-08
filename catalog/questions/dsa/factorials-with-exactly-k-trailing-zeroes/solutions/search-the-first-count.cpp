using namespace std;

class Solution {
public:
    int preimageSizeFZF(int k) {
        auto zeroes = [](long long x) {
            long long total = 0;
            while (x > 0) {
                x /= 5;
                total += x;
            }
            return total;
        };
        long long lo = 0, hi = 5LL * k;
        while (lo < hi) {
            long long mid = (lo + hi) / 2;
            if (zeroes(mid) < k) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return zeroes(lo) == k ? 5 : 0;
    }
};
