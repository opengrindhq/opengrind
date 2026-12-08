#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maximumCount(vector<int>& nums) {
        int negatives = lower_bound(nums.begin(), nums.end(), 0) - nums.begin();
        int positives = nums.end() - upper_bound(nums.begin(), nums.end(), 0);
        return max(negatives, positives);
    }
};
