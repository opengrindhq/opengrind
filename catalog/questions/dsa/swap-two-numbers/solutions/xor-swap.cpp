#include <vector>
using namespace std;

class Solution {
public:
    vector<int> swapTwoNumbers(int x, int y) {
        x ^= y;
        y ^= x;
        x ^= y;
        return {x, y};
    }
};
