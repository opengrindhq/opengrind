#include <vector>
using namespace std;

class Solution {
public:
    int swapBitPairs(int n) {
        unsigned int u = (unsigned int)n;
        return (int)(((u & 0xAAAAAAAAu) >> 1) | ((u & 0x55555555u) << 1));
    }
};
