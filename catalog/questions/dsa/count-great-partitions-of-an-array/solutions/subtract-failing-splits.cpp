#include <vector>
using namespace std;

class Solution {
public:
    int countPartitions(vector<int>& nums, int k) {
        const long long MOD = 1000000007LL;
        long long total = 0;
        for (int v : nums) total += v;
        if (total < 2LL * k) return 0;
        // small[s] counts the groups of small elements (each below k) whose sum is exactly s.
        vector<long long> small(k, 0);
        small[0] = 1;
        for (int v : nums) {
            if (v >= k) continue;
            for (int s = k - 1; s >= v; s--) small[s] = (small[s] + small[s - v]) % MOD;
        }
        // A failing group sums to less than k, so it holds only small elements.
        long long bad = 0;
        for (long long c : small) bad = (bad + c) % MOD;
        long long all = 1;
        for (size_t i = 0; i < nums.size(); i++) all = all * 2 % MOD;
        return (int)(((all - 2 * bad) % MOD + MOD) % MOD);
    }
};
