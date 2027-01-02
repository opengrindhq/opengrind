#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumBitwiseAnd(vector<int>& nums) {
        int n = nums.size();
        int best = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int value = nums[i] & nums[j];
                best = max(best, value);
            }
        }
        return best;
    }
};
