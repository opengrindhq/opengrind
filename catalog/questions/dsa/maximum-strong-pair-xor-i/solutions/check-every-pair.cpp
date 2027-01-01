#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumStrongPairXor(vector<int>& nums) {
        int n = nums.size();
        int best = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                int x = nums[i], y = nums[j];
                int gap = abs(x - y);
                int smaller = min(x, y);
                int value = x ^ y;
                if (gap <= smaller) {
                    best = max(best, value);
                }
            }
        }
        return best;
    }
};
