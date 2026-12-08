#include <vector>
using namespace std;

class Solution {
public:
    int smallestNumberWithDigitSum(int n) {
        int best = -1;
        for (int mask = 1; mask < 512; mask++) {
            int total = 0, value = 0;
            for (int d = 1; d <= 9; d++) {
                if (mask & (1 << (d - 1))) {
                    total += d;
                    value = value * 10 + d;
                }
            }
            if (total == n && (best == -1 || value < best)) {
                best = value;
            }
        }
        return best;
    }
};
