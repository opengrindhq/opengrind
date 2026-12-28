#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> powerOfTwoSubarrays(vector<int>& nums) {
        vector<vector<int>> result;
        for (int start = 0; start < (int)nums.size(); start++) {
            int total = 0;
            for (int end = start; end < (int)nums.size(); end++) {
                total += nums[end];
                if (total > 0 && (total & (total - 1)) == 0) result.push_back({start, end});
            }
        }
        return result;
    }
};
