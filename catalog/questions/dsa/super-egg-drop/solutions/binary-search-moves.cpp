#include <algorithm>
using namespace std;

class Solution {
public:
    int superEggDrop(int k, int n) {
        int lo = 1, hi = n;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            // Floors settled with mid drops: the sum of C(mid, i) for i from 1 to k.
            long long floors = 0, ways = 1;
            for (int i = 1; i <= min(k, mid); i++) {
                ways = ways * (mid - i + 1) / i; // C(mid, i): which i of the drops break an egg
                floors += ways;
                if (floors >= n) break;
            }
            if (floors >= n) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return lo;
    }
};
