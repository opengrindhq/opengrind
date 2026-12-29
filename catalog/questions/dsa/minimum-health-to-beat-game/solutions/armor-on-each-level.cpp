#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int minHealth(vector<int>& damage, int armor) {
        // The start needed with no armor.
        long long best = accumulate(damage.begin(), damage.end(), 0LL) + 1;
        for (int spot = 0; spot < (int)damage.size(); spot++) {
            int hit = damage[spot];
            int saved = min(armor, hit);
            vector<int> taken = damage;
            taken[spot] = hit - saved;
            long long lost = accumulate(taken.begin(), taken.end(), 0LL);
            long long needed = lost + 1;
            best = min(best, needed);
        }
        return (int)best;
    }
};
