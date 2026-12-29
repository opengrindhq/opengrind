#include <vector>
using namespace std;

class Solution {
public:
    vector<int> nearestSameBits(int n) {
        // Next number (Gosper's hack): adding the lowest 1 moves one 1 up; low holds the 1s to put back at the right end.
        int c = n & -n;
        int r = n + c;
        int changed = r ^ n;
        int low = (changed >> 2) / c;
        int nxt = r | low;

        // Previous number: from the right, find the first 1 that fits below its place with all the 1s to its right.
        int prev = -1;
        int ones = 0;
        for (int i = 0; i <= 30; i++) {
            if (!((n >> i) & 1)) continue;
            ones++;
            if (ones <= i) {
                int high = (n >> (i + 1)) << (i + 1);
                int packed = (1 << i) - (1 << (i - ones));
                prev = high | packed;
                break;
            }
        }
        return {nxt, prev};
    }
};
