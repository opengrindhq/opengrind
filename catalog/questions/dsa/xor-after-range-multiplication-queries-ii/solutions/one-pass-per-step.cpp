#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int xorAfterQueries(vector<int>& nums, vector<vector<int>>& queries) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        vector<long long> vals(nums.begin(), nums.end());
        map<int, vector<vector<int>>> groups;
        for (auto& q : queries) {
            groups[q[2]].push_back(q);
        }
        for (auto& entry : groups) {
            int k = entry.first;
            // change[i] is what the factor is multiplied by when a chain reaches index i.
            vector<long long> change(n, 1);
            for (auto& q : entry.second) {
                int l = q[0], r = q[1];
                long long v = q[3];
                int last = l + (r - l) / k * k;  // the last index this query multiplies
                int after = last + k;
                long long undo = modPow(v, MOD - 2, MOD);  // v * undo is 1 modulo MOD
                change[l] = change[l] * v % MOD;
                if (after < n) {
                    change[after] = change[after] * undo % MOD;
                }
            }
            vector<long long> factor(n, 1);
            for (int i = 0; i < n; i++) {
                int back = i - k;
                long long carried = back >= 0 ? factor[back] : 1;
                factor[i] = carried * change[i] % MOD;
                vals[i] = vals[i] * factor[i] % MOD;
            }
        }
        long long result = 0;
        for (long long x : vals) {
            result ^= x;
        }
        return (int)result;
    }

private:
    long long modPow(long long base, long long exp, long long mod) {
        long long result = 1;
        base %= mod;
        while (exp > 0) {
            if (exp & 1) {
                result = result * base % mod;
            }
            base = base * base % mod;
            exp >>= 1;
        }
        return result;
    }
};
