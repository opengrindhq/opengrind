#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxCircularSum(vector<int>& nums) {
        int n = nums.size();
        long long best = bestLine(nums, 1, n, 1);
        best = max(best, (long long)nums[0] + bestLine(nums, 2, n - 1, 1));
        best = max(best, (long long)nums[0] + nums[1] + bestLine(nums, 3, n - 1, 0));
        best = max(best, (long long)nums[0] + nums[n - 1] + bestLine(nums, 2, n - 2, 0));
        return (int)best;
    }

private:
    long long bestLine(const vector<int>& nums, int lo, int hi, int pairs) {
        const long long NEG = LLONG_MIN / 4;
        vector<vector<long long>> dp(pairs + 1, vector<long long>(3, NEG));
        dp[0][0] = 0;
        for (int i = lo; i < hi; i++) {
            long long x = nums[i];
            vector<vector<long long>> nxt(pairs + 1, vector<long long>(3, NEG));
            for (int k = 0; k <= pairs; k++) {
                for (int r = 0; r < 3; r++) {
                    long long v = dp[k][r];
                    if (v == NEG) continue;
                    nxt[k][0] = max(nxt[k][0], v);
                    if (r == 0) nxt[k][1] = max(nxt[k][1], v + x);
                    else if (r == 1 && k < pairs) nxt[k + 1][2] = max(nxt[k + 1][2], v + x);
                }
            }
            dp = nxt;
        }
        long long best = 0;
        for (auto &row : dp) for (long long v : row) best = max(best, v);
        return best;
    }
};
