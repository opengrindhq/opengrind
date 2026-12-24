#include <vector>
using namespace std;

class Solution {
public:
    vector<int> successfulPairs(vector<int>& spells, vector<int>& potions, long long success) {
        vector<int> counts;
        counts.reserve(spells.size());
        for (int spell : spells) {
            int total = 0;
            for (int potion : potions) {
                // The product can reach 10^10, which needs 64 bits.
                long long product = (long long)spell * potion;
                if (product >= success) total++;
            }
            counts.push_back(total);
        }
        return counts;
    }
};
