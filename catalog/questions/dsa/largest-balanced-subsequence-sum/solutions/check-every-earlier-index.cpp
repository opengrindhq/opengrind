#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long largestBalancedSum(vector<int>& nums) {
        int n = nums.size();
        vector<long long> bestEndingAt;
        for (int i = 0; i < n; i++) {
            long long before = 0;
            for (int j = 0; j < i; j++) {
                long long rise = (long long)nums[i] - nums[j];
                int distance = i - j;
                if (rise >= distance && bestEndingAt[j] > before) before = bestEndingAt[j];
            }
            bestEndingAt.push_back(nums[i] + before);
        }
        return *max_element(bestEndingAt.begin(), bestEndingAt.end());
    }
};
