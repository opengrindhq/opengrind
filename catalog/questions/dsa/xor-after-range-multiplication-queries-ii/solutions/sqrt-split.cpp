#include <cmath>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int xorAfterQueries(vector<int>& nums, vector<vector<int>>& queries) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        vector<long long> vals(nums.begin(), nums.end());
        int block = (int)sqrt(queries.size() / 3.0) + 1;
        map<int, vector<vector<int>>> groups;
        for (auto& q : queries) {
            int l = q[0], r = q[1], k = q[2];
            long long v = q[3];
            if (k >= block) {
                for (int idx = l; idx <= r; idx += k) {
                    vals[idx] = vals[idx] * v % MOD;
                }
            } else {
                groups[k].push_back(q);
            }
        }
        for (auto& entry : groups) {
            int k = entry.first;
            vector<long long> mult(n, 1);
            for (auto& q : entry.second) {
                int l = q[0], r = q[1];
                long long v = q[3];
                mult[l] = mult[l] * v % MOD;
                int last = l + (r - l) / k * k;  // the last index this query multiplies
                int after = last + k;
                if (after < n) {
                    long long undo = modPow(v, MOD - 2, MOD);  // v * undo is 1 modulo MOD
                    mult[after] = mult[after] * undo % MOD;
                }
            }
            for (int i = k; i < n; i++) {
                mult[i] = mult[i] * mult[i - k] % MOD;
            }
            for (int i = 0; i < n; i++) {
                vals[i] = vals[i] * mult[i] % MOD;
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
