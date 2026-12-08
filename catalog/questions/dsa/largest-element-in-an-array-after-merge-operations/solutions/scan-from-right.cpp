#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxArrayValue(vector<int>& nums) {
        long long best = 0;
        long long total = nums.back();
        for (int i = (int)nums.size() - 2; i >= 0; i--) {
            if (nums[i] <= total) {
                total += nums[i];
            } else {
                best = max(best, total);
                total = nums[i];
            }
        }
        return max(best, total);
    }
};
