#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minimumRecolors(string blocks, int k) {
        int n = (int)blocks.size();
        int best = k;
        for (int start = 0; start + k <= n; start++) {
            int whites = 0;  // every block of this window, from scratch
            for (int i = start; i < start + k; i++) {
                if (blocks[i] == 'W') whites++;
            }
            best = min(best, whites);
        }
        return best;
    }
};
