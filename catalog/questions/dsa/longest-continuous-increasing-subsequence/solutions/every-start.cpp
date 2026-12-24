#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findLengthOfLCIS(vector<int>& nums) {
        int best = 1;
        int n = nums.size();
        for (int start = 0; start < n; start++) {
            int end = start + 1;
            while (end < n && nums[end] > nums[end - 1]) {
                end++;
            }
            int length = end - start;
            best = max(best, length);
        }
        return best;
    }
};
