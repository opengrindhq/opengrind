#include <vector>
using namespace std;

class Solution {
public:
    vector<int> bitOperations(int n, int i) {
        int mask = 1 << i;
        int count = 0;
        for (int x = n; x != 0; x &= x - 1) count++;
        return {(n & mask) != 0 ? 1 : 0, n | mask, n & ~mask, n ^ mask, count};
    }
};
