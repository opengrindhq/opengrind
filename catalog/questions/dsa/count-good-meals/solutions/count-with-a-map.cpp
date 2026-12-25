#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countPairs(vector<int>& deliciousness) {
        const long long MOD = 1000000007LL;
        unordered_map<int, int> seen;  // score -> how many earlier dishes have it
        long long total = 0;
        for (int value : deliciousness) {
            int found = 0;
            // Sums are at most 2^21, so the powers 2^0 up to 2^21 cover every case.
            for (int k = 0; k <= 21; k++) {
                int partner = (1 << k) - value;
                auto it = seen.find(partner);
                int matches = it != seen.end() ? it->second : 0;
                found += matches;
            }
            total += found;
            seen[value]++;
        }
        return (int)(total % MOD);
    }
};
