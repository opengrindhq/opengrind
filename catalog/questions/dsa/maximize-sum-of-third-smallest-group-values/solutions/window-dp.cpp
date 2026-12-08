#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxThirdSum(vector<int>& nums) {
        int n = nums.size();
        vector<long long> dp(n + 1, -1);
        dp[0] = 0;
        for (int start = 0; start < n; start++) {
            if (dp[start] < 0) continue;
            int a = INT_MAX, b = INT_MAX, c = INT_MAX;
            for (int end = start + 1; end <= n; end++) {
                int v = nums[end - 1];
                if (v < a) { c = b; b = a; a = v; }
                else if (v < b) { c = b; b = v; }
                else if (v < c) { c = v; }
                if (end - start >= 3) dp[end] = max(dp[end], dp[start] + c);
            }
        }
        return dp[n];
    }
};
