#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int lengthOfLongestSubsequence(vector<int>& nums, int target) {
        // Only short lists can finish, so 62 bits are plenty.
        int n = min((int)nums.size(), 62);
        int best = -1;
        // Each bit of mask says whether the matching position is picked.
        for (long long mask = 0; mask < (1LL << n); mask++) {
            int total = 0;
            vector<int> picks;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) {
                    total += nums[i];
                    picks.push_back(i);
                }
            }
            int count = picks.size();
            if (total == target && count > best) best = count;
        }
        return best;
    }
};
