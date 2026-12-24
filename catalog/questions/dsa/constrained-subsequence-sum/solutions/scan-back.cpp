#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int constrainedSubsetSum(vector<int>& nums, int k) {
        int n = nums.size();
        vector<int> bestEnding;  // bestEnding[i]: the largest sum of a valid subsequence whose last pick is i
        for (int i = 0; i < n; i++) {
            int start = max(0, i - k);  // the furthest earlier pick in reach
            int carried = 0;  // starting fresh at i carries nothing
            for (int j = start; j < i; j++) {
                carried = max(carried, bestEnding[j]);
            }
            bestEnding.push_back(nums[i] + carried);
        }
        return *max_element(bestEnding.begin(), bestEnding.end());
    }
};
