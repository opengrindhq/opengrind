#include <algorithm>
using namespace std;

class Solution {
public:
    int superEggDrop(int k, int n) {
        int lo = 1, hi = n;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            if (covers(k, n, mid)) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return lo;
    }

private:
    // Floors settled with this many drops: the sum of C(moves, i) for i from 1 to k.
    bool covers(int k, int n, int moves) {
        long long total = 0, term = 1;
        for (int i = 1; i <= min(k, moves); i++) {
            term = term * (moves - i + 1) / i;
            total += term;
            if (total >= n) return true;
        }
        return false;
    }
};
