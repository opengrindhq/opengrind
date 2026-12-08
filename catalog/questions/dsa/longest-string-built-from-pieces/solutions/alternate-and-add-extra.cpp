#include <algorithm>
using namespace std;

class Solution {
public:
    int longestBuiltString(int x, int y, int z) {
        // Equal counts let every piece be used: AA and BB alternate, and the AB pieces go where they cannot clash.
        if (x == y) return 2 * (x + y + z);
        // Otherwise the smaller count sets the pairs, and the larger kind adds one extra piece at an end.
        return 2 * (2 * min(x, y) + z + 1);
    }
};
