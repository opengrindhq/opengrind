#include <string>
using namespace std;

class Solution {
public:
    int criticalBlocks(string top, string bottom) {
        const string* rows[2] = {&top, &bottom};
        int n = top.size();
        int count = 0;
        for (int c = 1; c < n - 1; c++) {
            for (int r = 0; r < 2; r++) {
                // own: the block and its two side neighbours; facing: the three blocks across from them
                bool own = rows[r]->compare(c - 1, 3, "...") == 0;
                bool facing = rows[1 - r]->compare(c - 1, 3, "x.x") == 0;
                if (own && facing) count++;
            }
        }
        return count;
    }
};
