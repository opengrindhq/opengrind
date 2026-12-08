#include <vector>
using namespace std;

class Solution {
public:
    int countGoodSubsets(vector<int>& nums) {
        const long long mod = 1000000007LL;
        vector<int> primes = {2, 3, 5, 7, 11, 13, 17, 19, 23, 29};
        vector<long long> counts(31, 0);
        int ones = 0;
        for (int v : nums) {
            if (v == 1) ones++;
            else counts[v]++;
        }
        vector<long long> ways(1 << primes.size(), 0);
        ways[0] = 1;
        for (int v = 2; v <= 30; v++) {
            if (counts[v] == 0) continue;
            int m = 0, rest = v;
            bool squareFree = true;
            for (int i = 0; i < (int)primes.size(); i++) {
                if (rest % primes[i] == 0) {
                    rest /= primes[i];
                    if (rest % primes[i] == 0) squareFree = false;
                    m |= 1 << i;
                }
            }
            if (!squareFree) continue;
            for (int mask = (int)ways.size() - 1; mask >= 0; mask--) {
                if ((mask & m) == 0 && ways[mask] != 0) {
                    ways[mask | m] = (ways[mask | m] + ways[mask] * counts[v]) % mod;
                }
            }
        }
        long long total = 0;
        for (size_t mask = 1; mask < ways.size(); mask++) total = (total + ways[mask]) % mod;
        long long power = 1;
        for (int i = 0; i < ones; i++) power = power * 2 % mod;
        return (int)(total * power % mod);
    }
};
