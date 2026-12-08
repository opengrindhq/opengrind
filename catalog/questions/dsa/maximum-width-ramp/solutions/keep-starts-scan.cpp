#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxWidthRamp(vector<int>& nums) {
        vector<int> starts;
        for (int i = 0; i < (int)nums.size(); i++) {
            if (starts.empty() || nums[i] < nums[starts.back()]) {
                starts.push_back(i);
            }
        }
        int best = 0;
        for (int j = (int)nums.size() - 1; j >= 0; j--) {
            while (!starts.empty() && nums[starts.back()] <= nums[j]) {
                best = max(best, j - starts.back());
                starts.pop_back();
            }
        }
        return best;
    }
};
