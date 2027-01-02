#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxThirdSum(vector<int>& nums) {
        int n = nums.size();
        // dp[i] is the highest total for the first i values; -1 means no split yet
        vector<long long> dp(n + 1, -1);
        dp[0] = 0;
        for (int start = 0; start < n; start++) {
            if (dp[start] < 0) continue;
            // three smallest in the piece
            int first = INT_MAX, second = INT_MAX, third = INT_MAX;
            for (int end = start + 1; end <= n; end++) {
                int value = nums[end - 1];
                if (value < first) { third = second; second = first; first = value; }
                else if (value < second) { third = second; second = value; }
                else if (value < third) { third = value; }
                if (end - start >= 3) {
                    long long offer = dp[start] + third;
                    dp[end] = max(dp[end], offer);
                }
            }
        }
        return dp[n];
    }
};
