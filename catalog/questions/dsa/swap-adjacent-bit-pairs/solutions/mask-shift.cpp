#include <vector>
using namespace std;

class Solution {
public:
    int swapBitPairs(int n) {
        unsigned int u = (unsigned int)n;
        unsigned int evens = u & 0xAAAAAAAAu;  // the bits at even positions, the rest 0
        unsigned int down = evens >> 1;
        unsigned int odds = u & 0x55555555u;   // the bits at odd positions, the rest 0
        unsigned int up = odds << 1;
        return (int)(down | up);
    }
};
