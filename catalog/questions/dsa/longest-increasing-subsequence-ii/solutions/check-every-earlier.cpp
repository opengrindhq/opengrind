#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int lengthOfLIS(vector<int>& nums, int k) {
        vector<int> best;  // best[i] is the longest valid subsequence that ends at nums[i]
        int longest = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            int v = nums[i];
            int low = max(v - k, 0);  // v can follow any value from low up to v - 1
            int found = 0;
            for (int j = 0; j < i; j++) {
                if (low <= nums[j] && nums[j] < v) found = max(found, best[j]);
            }
            int length = found + 1;
            best.push_back(length);
            longest = max(longest, length);
        }
        return longest;
    }
};
