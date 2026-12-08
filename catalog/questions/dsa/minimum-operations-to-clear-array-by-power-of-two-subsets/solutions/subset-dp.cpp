#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        int n = nums.size();
        int full = (1 << n) - 1;
        vector<long long> total(full + 1, 0);
        for (int mask = 1; mask <= full; mask++) {
            int low = mask & -mask;
            long long v = nums[__builtin_ctz(low)];
            total[mask] = total[mask ^ low] + v * v;
        }
        vector<bool> valid(full + 1, false);
        for (int mask = 1; mask <= full; mask++) {
            long long s = total[mask];
            valid[mask] = s > 0 && (s & (s - 1)) == 0;
        }
        const int INF = 1000000000;
        vector<int> best(full + 1, INF);
        best[0] = 0;
        for (int mask = 1; mask <= full; mask++) {
            int low = mask & -mask;
            int rest = mask ^ low;
            int sub = rest;
            while (true) {
                int group = sub | low;
                if (valid[group] && best[mask ^ group] + 1 < best[mask]) {
                    best[mask] = best[mask ^ group] + 1;
                }
                if (sub == 0) break;
                sub = (sub - 1) & rest;
            }
        }
        return best[full] < INF ? best[full] : -1;
    }
};
