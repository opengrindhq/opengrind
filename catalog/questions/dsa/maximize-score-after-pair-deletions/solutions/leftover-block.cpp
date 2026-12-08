#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxScore(vector<int>& nums) {
        int total = 0;
        for (int x : nums) total += x;
        if (nums.size() % 2 == 1) {
            return total - *min_element(nums.begin(), nums.end());
        }
        int bestPair = nums[0] + nums[1];
        for (size_t i = 1; i + 1 < nums.size(); i++) {
            bestPair = min(bestPair, nums[i] + nums[i + 1]);
        }
        return total - bestPair;
    }
};
