#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumCost(vector<int>& nums) {
        int n = nums.size();
        int best = INT_MAX;
        for (int i = 1; i < n - 1; i++) {      // where the second piece starts
            for (int j = i + 1; j < n; j++) {  // where the third piece starts
                int total = nums[0] + nums[i] + nums[j];
                best = min(best, total);
            }
        }
        return best;
    }
};
