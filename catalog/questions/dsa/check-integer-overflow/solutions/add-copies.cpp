#include <algorithm>
#include <climits>
#include <cstdlib>
using namespace std;

class Solution {
public:
    bool multiplyOverflows(int a, int b) {
        if (a == 0 || b == 0) return false;
        // Only INT_MIN times 1 fits. Past here, abs is safe in 32 bits.
        if (a == INT_MIN || b == INT_MIN) return a != 1 && b != 1;
        int count = min(abs(a), abs(b)), size = max(abs(a), abs(b));
        int total = 0;
        if ((a < 0) == (b < 0)) {
            for (int copy = 1; copy <= count; copy++) {
                int room = INT_MAX - total;
                if (size > room) return true;
                total += size;
            }
        } else {
            for (int copy = 1; copy <= count; copy++) {
                int room = INT_MIN - total;
                if (-size < room) return true;
                total -= size;
            }
        }
        return false;
    }
};
