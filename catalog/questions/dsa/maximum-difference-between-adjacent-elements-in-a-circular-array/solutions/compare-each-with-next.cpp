#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int maxAdjacentDistance(vector<int>& nums) {
        int n = nums.size();
        int best = 0;
        for (int i = 0; i < n; i++) {
            int j = (i + 1) % n; // the last position wraps around to the first
            int gap = abs(nums[i] - nums[j]);
            best = max(best, gap);
        }
        return best;
    }
};
