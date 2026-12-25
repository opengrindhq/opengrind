#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    long long largestPerimeter(vector<int>& nums) {
        sort(nums.begin(), nums.end());
        long long best = -1;
        for (int i = 2; i < (int)nums.size(); i++) {
            long long shorter_sum = 0;
            for (int j = 0; j < i; j++) {
                shorter_sum += nums[j];
            }
            if (shorter_sum > nums[i]) {
                best = shorter_sum + nums[i];
            }
        }
        return best;
    }
};
