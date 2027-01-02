#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxCircularSum(vector<int>& nums) {
        int last = (int)nums.size() - 1;
        // Each case settles position 0 and its neighbours: what is taken, the row still free, the pairs left for it.
        int cases[4][4] = {
            {0, 1, last + 1, 1},                    // 0 left out
            {nums[0], 2, last, 1},                  // 0 alone: 1 and last left out
            {nums[0] + nums[1], 3, last, 0},        // 0 and 1 are the pair: 2 and last left out
            {nums[0] + nums[last], 2, last - 1, 0}, // last and 0 are the pair: 1 and last - 1 left out
        };
        long long best = 0;
        for (auto &c : cases) {
            int taken = c[0], lo = c[1], hi = c[2], pairs = c[3];
            long long rowBest = bestLine(nums, lo, hi, pairs);
            long long total = taken + rowBest;
            best = max(best, total);
        }
        return (int)best;
    }

private:
    // The best total on the straight row lo..hi-1, with at most `pairs` runs of two.
    // dp[k][r]: k pairs used so far, and the run that ends here has r positions.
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
