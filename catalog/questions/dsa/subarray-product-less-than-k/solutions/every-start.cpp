#include <vector>
using namespace std;

class Solution {
public:
    int numSubarrayProductLessThanK(vector<int>& nums, int k) {
        int count = 0;
        for (int start = 0; start < (int)nums.size(); start++) {
            long long product = 1;
            int added = 0;
            for (int end = start; end < (int)nums.size(); end++) {
                product *= nums[end];
                if (product >= k) break;
                added++;
            }
            count += added;
        }
        return count;
    }
};
