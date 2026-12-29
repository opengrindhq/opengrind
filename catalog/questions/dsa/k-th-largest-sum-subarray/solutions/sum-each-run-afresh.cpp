#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int kthLargestSubarraySum(vector<int>& nums, int k) {
        vector<int> sums;
        int n = nums.size();
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                // Forget the last sum and add this run from its first element.
                int size = end - start + 1;
                int total = 0;
                for (int offset = 0; offset < size; offset++) {
                    total += nums[start + offset];
                }
                sums.push_back(total);
            }
        }
        sort(sums.begin(), sums.end());
        int place = sums.size() - k;
        return sums[place];
    }
};
