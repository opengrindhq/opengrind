#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countPairs(vector<int>& deliciousness) {
        const long long MOD = 1000000007LL;
        unordered_map<int, long long> seen;
        long long total = 0;
        for (int value : deliciousness) {
            // Sums are at most 2^21, so the powers 2^0 up to 2^21 cover every case.
            for (int k = 0; k <= 21; k++) {
                long long p = 1LL << k;
                auto it = seen.find((int)(p - value));
                if (it != seen.end()) total += it->second;
            }
            seen[value]++;
        }
        return (int)(total % MOD);
    }
};
