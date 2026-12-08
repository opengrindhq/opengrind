#include <vector>
using namespace std;

class Solution {
public:
    int countMonsters(int levels, int modulus) {
        vector<long long> counts(modulus, 0);
        counts[2] = 1;
        long long total = 1;
        for (int level = 1; level < levels; level++) {
            vector<long long> next(modulus, 0);
            for (int p = 0; p < modulus; p++) {
                if (counts[p] == 0) continue;
                int produced = (p * p + 1) % modulus;
                for (int q = 0; q < produced; q++)
                    next[q] = (next[q] + counts[p]) % modulus;
            }
            counts = next;
            for (long long c : counts) total = (total + c) % modulus;
        }
        return (int)total;
    }
};
