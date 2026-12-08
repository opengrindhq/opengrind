#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int movesToMakeZigzag(vector<int>& nums) {
        int n = nums.size();
        int best = INT_MAX;
        for (int lowStart = 0; lowStart <= 1; lowStart++) {
            int total = 0;
            for (int i = lowStart; i < n; i += 2) {
                int smallest = INT_MAX;
                if (i > 0) smallest = min(smallest, nums[i - 1]);
                if (i + 1 < n) smallest = min(smallest, nums[i + 1]);
                if (smallest != INT_MAX) total += max(0, nums[i] - (smallest - 1));
            }
            best = min(best, total);
        }
        return best;
    }
};
