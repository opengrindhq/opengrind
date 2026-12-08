#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    double minimumAverage(vector<int>& nums) {
        sort(nums.begin(), nums.end());
        int n = nums.size();
        int smallestSum = INT_MAX;
        for (int i = 0; i < n / 2; i++) {
            smallestSum = min(smallestSum, nums[i] + nums[n - 1 - i]);
        }
        return smallestSum / 2.0;
    }
};
