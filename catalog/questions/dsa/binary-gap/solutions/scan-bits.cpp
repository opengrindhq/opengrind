#include <algorithm>
using namespace std;

class Solution {
public:
    int binaryGap(int n) {
        int best = 0;
        int last = -1;
        int position = 0;
        while (n > 0) {
            int bit = n & 1;
            if (bit) {
                if (last >= 0) {
                    int distance = position - last;
                    best = max(best, distance);
                }
                last = position;
            }
            n >>= 1;
            position++;
        }
        return best;
    }
};
