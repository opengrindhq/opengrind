#include <vector>
using namespace std;

class Solution {
public:
    int countProductSubsequences(vector<int>& nums, int p) {
        const long long MOD = 1000000007LL;
        // ways[v] counts the subsequences so far with product v. The empty choice has product 1.
        vector<long long> ways(p + 1, 0);
        ways[1] = 1;
        for (int x : nums) {
            if (x > p) continue;
            // Downward, so box v / x has not changed yet and x is used at most once.
            for (int v = p; v >= x; v--) {
                int remainder = v % x;
                if (remainder == 0) {
                    int before = v / x;
                    long long without = ways[v];
                    long long joined = ways[before];
                    ways[v] = (without + joined) % MOD;
                }
            }
        }
        long long total = 0;
        for (long long w : ways) total = (total + w) % MOD;
        return (int)((total - 1 + MOD) % MOD);
    }
};
