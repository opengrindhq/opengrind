#include <vector>
using namespace std;

class Solution {
public:
    bool checkSubarraySum(vector<int>& nums, int k) {
        int n = nums.size();
        for (int start = 0; start < n; start++) {
            long long total = 0;
            for (int end = start; end < n; end++) {
                total += nums[end];  // the sum of the run from start to end
                long long remainder = total % k;
                if (end > start && remainder == 0) return true;
            }
        }
        return false;
    }
};
