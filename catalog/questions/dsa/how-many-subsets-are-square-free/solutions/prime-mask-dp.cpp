#include <vector>
using namespace std;

class Solution {
public:
    int squareFreeSubsets(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        const vector<int> PRIMES = {2, 3, 5, 7, 11, 13, 17, 19, 23, 29};
        vector<long long> counts(31, 0);
        for (int v : nums) {
            counts[v]++;
        }
        vector<int> values;
        for (int v = 2; v <= 30; v++) {
            if (counts[v] > 0) {
                values.push_back(v);
            }
        }
        // A prime that divides no value never needs a bit.
        vector<int> primes;
        for (int p : PRIMES) {
            for (int v : values) {
                if (v % p == 0) {
                    primes.push_back(p);
                    break;
                }
            }
        }
        vector<long long> ways(1 << primes.size(), 0);
        ways[0] = 1;
        for (int v : values) {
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
            // Only one copy of v can be picked, since copies share every prime; each copy is a separate choice.
            for (int used = 0; used < (int)ways.size(); used++) {
                if ((used & mask) == 0) {
                    ways[used | mask] = (ways[used | mask] + ways[used] * counts[v]) % MOD;
                }
            }
        }
        long long total = 0;
        for (long long w : ways) {
            total = (total + w) % MOD;
        }
        long long withOnes = total;
        for (int i = 0; i < counts[1]; i++) {
            withOnes = withOnes * 2 % MOD;
        }
        long long answer = (withOnes - 1 + MOD) % MOD;
        return (int)answer;
    }
};
