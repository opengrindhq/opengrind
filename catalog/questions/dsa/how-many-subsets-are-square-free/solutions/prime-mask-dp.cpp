#include <vector>
using namespace std;

class Solution {
public:
    int squareFreeSubsets(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        const vector<int> primes = {2, 3, 5, 7, 11, 13, 17, 19, 23, 29};
        vector<long long> counts(31, 0);
        for (int v : nums) {
            counts[v]++;
        }
        const int full = 1 << primes.size();
        vector<long long> ways(full, 0);
        ways[0] = 1;
        for (int v = 2; v <= 30; v++) {
            if (counts[v] == 0) {
                continue;
            }
            int mask = 0;
            bool squareFree = true;
            for (int i = 0; i < (int)primes.size(); i++) {
                int p = primes[i];
                if (v % (p * p) == 0) {
                    squareFree = false;
                    break;
                }
                if (v % p == 0) {
                    mask |= 1 << i;
                }
            }
            if (!squareFree) {
                continue;
            }
            for (int used = full - 1; used >= 0; used--) {
                if ((used & mask) == 0) {
                    ways[used | mask] = (ways[used | mask] + ways[used] * counts[v]) % MOD;
                }
            }
        }
        long long total = 0;
        for (long long w : ways) {
            total = (total + w) % MOD;
        }
        long long power = 1;
        for (long long i = 0; i < counts[1]; i++) {
            power = power * 2 % MOD;
        }
        return (int)((total * power % MOD - 1 + MOD) % MOD);
    }
};
