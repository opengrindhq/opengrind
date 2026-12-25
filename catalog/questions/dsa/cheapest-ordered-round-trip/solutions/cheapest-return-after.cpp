#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int cheapestOrderedRoundTrip(vector<int>& departureCosts, vector<int>& returnCosts) {
        int n = (int)departureCosts.size();
        if (n < 2) return -1;
        int cheapestReturn = returnCosts[n - 1];
        int best = departureCosts[n - 2] + cheapestReturn;
        for (int i = n - 2; i >= 0; i--) {
            int total = departureCosts[i] + cheapestReturn;
            best = min(best, total);
            // Only now may day i be a return, for earlier departures.
            cheapestReturn = min(cheapestReturn, returnCosts[i]);
        }
        return best;
    }
};
