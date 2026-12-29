#include <vector>
using namespace std;

class Solution {
public:
    int countMonsters(int levels, int modulus) {
        vector<int> counts(modulus, 0);  // monsters of each power in the level before
        counts[2] = 1;
        int total = 1;
        for (int level = 2; level <= levels; level++) {
            vector<int> following(modulus, 0);  // monsters of each power in this level
            for (int p = 0; p < modulus; p++) {
                if (counts[p] == 0) continue;
                int produced = (p * p + 1) % modulus;
                for (int q = 0; q < produced; q++)
                    following[q] = (following[q] + counts[p]) % modulus;
                int made = counts[p] * produced;
                total = (total + made) % modulus;
            }
            counts = following;
        }
        return total;
    }
};
