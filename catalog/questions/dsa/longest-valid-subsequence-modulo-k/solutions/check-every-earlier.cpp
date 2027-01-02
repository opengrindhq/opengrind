#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumLength(vector<int>& nums, int k) {
        int best = 1;
        int n = nums.size();
        for (int target = 0; target < k; target++) {
            // dp[i]: the longest valid subsequence with this target that ends at position i.
            vector<int> dp(n, 1);
            for (int i = 0; i < n; i++) {
                int length = 1;  // the value alone
                for (int j = 0; j < i; j++) {
                    if ((nums[j] + nums[i]) % k == target && dp[j] + 1 > length) {
                        length = dp[j] + 1;
                    }
                }
                dp[i] = length;
            }
            best = max(best, *max_element(dp.begin(), dp.end()));
        }
        return best;
    }
};
