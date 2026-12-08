#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxXsAfterFlip(string s) {
        int total = 0;
        for (char c : s) if (c == 'X') total++;
        int best = -1000000000, cur = 0;
        for (char c : s) {
            int v = c == 'Y' ? 1 : -1;
            cur = max(cur + v, v);
            best = max(best, cur);
        }
        return total + best;
    }
};
