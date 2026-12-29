#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int bestPicksSumAfterUpdates(vector<int>& nums, vector<vector<int>>& queries) {
        const long long MOD = 1000000007LL;
        const long long NEG = -1000000000000000LL;  // stands in for "no such choice"
        long long total = 0;
        for (auto& q : queries) {
            nums[q[0]] = q[1];
            // Walk the whole array again after each update. take: best sum that picks the last element seen;
            // skip: best sum that does not (the empty choice gives 0).
            long long take = NEG, skip = 0;
            for (int v : nums) {
                long long picked = skip + v;
                skip = max(take, skip);
                take = picked;
            }
            long long best = max(take, skip);
            total = (total + best) % MOD;
        }
        return (int)total;
    }
};
