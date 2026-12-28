#include <vector>
using namespace std;

class Solution {
public:
    int xorAfterQueries(vector<int>& nums, vector<vector<int>>& queries) {
        const long long MOD = 1000000007LL;
        vector<long long> vals(nums.begin(), nums.end());
        for (auto& q : queries) {
            int l = q[0], r = q[1], k = q[2];
            long long v = q[3];
            int idx = l;
            while (idx <= r) {
                vals[idx] = vals[idx] * v % MOD;
                idx += k;
            }
        }
        long long result = 0;
        for (long long x : vals) {
            result ^= x;
        }
        return (int)result;
    }
};
