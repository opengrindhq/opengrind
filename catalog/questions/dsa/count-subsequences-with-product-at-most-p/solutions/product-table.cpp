#include <vector>
using namespace std;

class Solution {
public:
    int countProductSubsequences(vector<int>& nums, int p) {
        const long long MOD = 1000000007LL;
        vector<long long> ways(p + 1, 0);
        ways[1] = 1;
        for (int x : nums) {
            if (x > p) continue;
            for (int v = p; v >= x; v--) {
                if (v % x == 0) {
                    ways[v] = (ways[v] + ways[v / x]) % MOD;
                }
            }
        }
        long long total = 0;
        for (long long w : ways) total = (total + w) % MOD;
        return (int)((total - 1 + MOD) % MOD);
    }
};
