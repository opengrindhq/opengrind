#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int cheapestOrderedRoundTrip(vector<int>& departureCosts, vector<int>& returnCosts) {
        int n = (int)departureCosts.size();
        if (n < 2) return -1;
        int cheapestDeparture = departureCosts[0];
        int best = cheapestDeparture + returnCosts[1];
        for (int j = 1; j < n; j++) {
            best = min(best, cheapestDeparture + returnCosts[j]);
            // Only now may day j serve as a departure for later returns.
            cheapestDeparture = min(cheapestDeparture, departureCosts[j]);
        }
        return best;
    }
};
