#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        int full = 1 << nums.size();
        vector<long long> total(full, 0);
        vector<bool> valid(full, false);
        for (int mask = 1; mask < full; mask++) {
            int low = mask & -mask;  // the first number of the set
            int others = mask ^ low;
            long long value = nums[__builtin_ctz(low)];
            long long square = value * value;
            total[mask] = total[others] + square;
            valid[mask] = total[mask] > 0 && (total[mask] & (total[mask] - 1)) == 0;
        }
        const int INF = 1000000000;  // this set can't be cleared
        vector<int> best(full, INF);
        best[0] = 0;
        for (int mask = 1; mask < full; mask++) {
            int low = mask & -mask;  // some group has to take the first number
            int rest = mask ^ low;
            int result = INF;
            int sub = rest;
            while (true) {
                int group = sub | low;
                int left = mask ^ group;
                if (valid[group]) {
                    int operations = best[left] + 1;
                    result = min(result, operations);
                }
                if (sub == 0) break;
                sub = (sub - 1) & rest;
            }
            best[mask] = result;
        }
        return best[full - 1] < INF ? best[full - 1] : -1;
    }
};
