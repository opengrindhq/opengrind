#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubarraySumAtMostK(vector<int>& nums, int k) {
        int best = 0;
        int n = nums.size();
        for (int start = 0; start < n; start++) {
            long long total = 0;
            int longest = 0;  // the longest run from this start with a sum of at most k
            for (int end = start; end < n; end++) {
                total += nums[end];
                if (total <= k) longest = end - start + 1;
            }
            best = max(best, longest);
        }
        return best;
    }
};
