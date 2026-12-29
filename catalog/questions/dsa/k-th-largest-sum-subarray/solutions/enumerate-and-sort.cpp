#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int kthLargestSubarraySum(vector<int>& nums, int k) {
        vector<int> sums;
        int n = nums.size();
        for (int start = 0; start < n; start++) {
            int total = 0;
            for (int end = start; end < n; end++) {
                total += nums[end];
                sums.push_back(total);
            }
        }
        sort(sums.begin(), sums.end());
        int place = sums.size() - k;
        return sums[place];
    }
};
