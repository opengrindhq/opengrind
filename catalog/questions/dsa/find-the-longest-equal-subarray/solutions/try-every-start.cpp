#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestEqualSubarray(vector<int>& nums, int k) {
        int n = nums.size();
        int best = 0;
        for (int start = 0; start < n; start++) {
            int value = nums[start];
            int deleted = 0;
            for (int end = start; end < n; end++) {
                if (nums[end] != value) {
                    deleted++;
                    if (deleted > k) break;
                }
                int kept = end - start + 1 - deleted;
                best = max(best, kept);
            }
        }
        return best;
    }
};
