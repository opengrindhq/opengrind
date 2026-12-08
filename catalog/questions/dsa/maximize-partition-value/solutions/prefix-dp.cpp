#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPartitionValue(vector<int>& nums, int k) {
        int n = nums.size();
        const int NEG = INT_MIN / 2;
        vector<int> prev(n + 1, NEG);
        prev[0] = 0;
        for (int i = 1; i <= k; i++) {
            vector<int> cur(n + 1, NEG);
            for (int j = i; j <= n; j++) {
                int lo = nums[j - 1], hi = nums[j - 1], total = 0, best = NEG;
                for (int p = j - 1; p >= i - 1; p--) {
                    int x = nums[p];
                    total += x;
                    lo = min(lo, x);
                    hi = max(hi, x);
                    if (prev[p] != NEG) best = max(best, prev[p] + total - lo + hi);
                }
                cur[j] = best;
            }
            prev = cur;
        }
        return prev[n];
    }
};
