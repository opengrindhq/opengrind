#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> successfulPairs(vector<int>& spells, vector<int>& potions, long long success) {
        vector<int> ordered = potions;
        sort(ordered.begin(), ordered.end());
        int m = ordered.size();
        vector<int> counts;
        counts.reserve(spells.size());
        for (int spell : spells) {
            // Find the first potion, in strength order, whose product with this spell reaches the target.
            int lo = 0, hi = m;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                long long product = (long long)spell * ordered[mid];
                if (product >= success) hi = mid;
                else lo = mid + 1;
            }
            counts.push_back(m - lo);
        }
        return counts;
    }
};
