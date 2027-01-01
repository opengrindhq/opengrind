#include <vector>
using namespace std;

class Solution {
public:
    int countPartitions(vector<int>& nums, int k) {
        const long long MOD = 1000000007LL;
        long long total = 0;
        for (int v : nums) total += v;
        if (total < 2LL * k) return 0;
        // small[s] counts the groups with a sum of exactly s, for every s below k.
        vector<long long> small(k, 0);
        small[0] = 1;  // the empty group
        for (int v : nums) {
            if (v >= k) continue;  // a group below k can't hold v
            // Going down, small[rest] has not counted v yet, so each element is used at most once.
            for (int s = k - 1; s >= v; s--) {
                int rest = s - v;
                long long skip = small[s];     // v stays out of the group
                long long take = small[rest];  // v goes into the group
                small[s] = (skip + take) % MOD;
            }
        }
        long long allSplits = 1;
        for (size_t i = 0; i < nums.size(); i++) allSplits = allSplits * 2 % MOD;
        long long bad = 0;  // the splits where group one is below k
        for (long long ways : small) bad = (bad + ways) % MOD;
        long long oneOk = (allSplits - bad + MOD) % MOD;  // the splits where group one reaches k
        long long great = (oneOk - bad + MOD) % MOD;  // of those, drop the splits where group two is below k
        return (int)great;
    }
};
