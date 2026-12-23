#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int maxScore(vector<int>& nums) {
        int size = nums.size();
        int full = (1 << size) - 1;
        // dp[mask] is the best score once the numbers in mask are removed, or -1 if no game reaches that mask.
        vector<int> dp(1 << size, -1);
        dp[0] = 0;
        for (int mask = 0; mask < full; mask++) {
            if (dp[mask] < 0) continue;
            int turn = __builtin_popcount(mask) / 2 + 1;
            for (int i = 0; i < size; i++) {
                if ((mask >> i) & 1) continue;
                for (int j = i + 1; j < size; j++) {
                    if ((mask >> j) & 1) continue;
                    int next = mask | (1 << i) | (1 << j);
                    int common = gcd(nums[i], nums[j]);
                    int gain = turn * common;
                    int score = dp[mask] + gain;
                    int kept = max(dp[next], score);
                    dp[next] = kept;
                }
            }
        }
        return dp[full];
    }
};
