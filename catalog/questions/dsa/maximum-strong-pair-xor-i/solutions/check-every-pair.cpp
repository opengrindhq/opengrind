#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumStrongPairXor(vector<int>& nums) {
        int best = 0;
        for (int x : nums) {
            for (int y : nums) {
                if (abs(x - y) <= min(x, y)) {
                    best = max(best, x ^ y);
                }
            }
        }
        return best;
    }
};
