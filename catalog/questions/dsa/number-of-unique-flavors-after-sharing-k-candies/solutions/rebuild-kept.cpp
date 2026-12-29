#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int uniqueFlavorsAfterSharing(vector<int>& candies, int k) {
        int best = 0;
        int n = candies.size();
        for (int start = 0; start <= n - k; start++) {
            // Candies start to stop - 1 are given away.
            int stop = start + k;
            unordered_set<int> flavors(candies.begin(), candies.begin() + start);
            flavors.insert(candies.begin() + stop, candies.end());
            int distinct = flavors.size();
            best = max(best, distinct);
        }
        return best;
    }
};
