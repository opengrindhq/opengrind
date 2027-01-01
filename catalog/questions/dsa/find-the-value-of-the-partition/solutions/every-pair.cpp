#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int findValueOfPartition(vector<int>& nums) {
        int n = nums.size();
        int best = INT_MAX;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int low = min(nums[i], nums[j]);
                int high = max(nums[i], nums[j]);
                int gap = high - low;
                best = min(best, gap);
            }
        }
        return best;
    }
};
