#include <vector>
using namespace std;

class Solution {
public:
    int largestUnbuyablePrice(int first, int second) {
        return first * second - first - second;
    }
};
