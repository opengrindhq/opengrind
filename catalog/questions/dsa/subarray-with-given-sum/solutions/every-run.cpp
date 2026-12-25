#include <vector>
using namespace std;

class Solution {
public:
    vector<int> subarrayWithGivenSum(vector<int>& nums, long long target) {
        int n = (int)nums.size();
        for (int start = 0; start < n; start++) {
            long long total = 0;
            for (int end = start; end < n; end++) {
                total += nums[end];  // the sum of the run from start to end
                if (total == target) {
                    return {start, end};
                }
            }
        }
        return {-1, -1};
    }
};
