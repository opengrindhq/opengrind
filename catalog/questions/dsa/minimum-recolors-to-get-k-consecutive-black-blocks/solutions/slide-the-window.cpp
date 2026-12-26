#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minimumRecolors(string blocks, int k) {
        int n = (int)blocks.size();
        int whites = 0;
        for (int i = 0; i < k; i++) {
            if (blocks[i] == 'W') whites++;
        }
        int best = whites;
        for (int i = k; i < n; i++) {
            char entering = blocks[i];
            char leaving = blocks[i - k];
            if (entering == 'W') whites++;
            if (leaving == 'W') whites--;
            best = min(best, whites);
        }
        return best;
    }
};
