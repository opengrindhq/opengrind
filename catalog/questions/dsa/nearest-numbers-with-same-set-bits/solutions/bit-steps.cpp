#include <vector>
using namespace std;

class Solution {
public:
    vector<int> nearestSameBits(int n) {
        int c = n & -n;
        int r = n + c;
        int nxt = (((r ^ n) >> 2) / c) | r;
        int prev = -1;
        for (int i = 1; i <= 30; i++) {
            if (!((n >> i) & 1)) continue;
            int p = __builtin_popcount(n & ((1 << i) - 1)) + 1;
            if (p <= i) {
                prev = ((n >> (i + 1)) << (i + 1)) | ((1 << i) - (1 << (i - p)));
                break;
            }
        }
        return {nxt, prev};
    }
};
