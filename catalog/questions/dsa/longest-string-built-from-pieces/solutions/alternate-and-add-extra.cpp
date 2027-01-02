#include <algorithm>
using namespace std;

class Solution {
public:
    int longestBuiltString(int x, int y, int z) {
        // Each pair is one AA and one BB, so the smaller count sets how many there are.
        int pairs = min(x, y);
        // The kind with more pieces can add one extra at an end. Equal counts leave nothing to add.
        int extra = x == y ? 0 : 1;
        // Every AB piece fits too.
        int pieces = 2 * pairs + extra + z;
        return 2 * pieces;
    }
};
