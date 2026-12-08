#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minMax(int a, int b) {
        int diff = a - b;
        // All ones when a is smaller, zero otherwise.
        int mask = diff >> 31;
        int low = b + (diff & mask);
        int high = a - (diff & mask);
        return {low, high};
    }
};
