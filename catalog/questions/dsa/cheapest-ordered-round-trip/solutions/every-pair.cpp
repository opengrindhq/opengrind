#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int cheapestOrderedRoundTrip(vector<int>& departureCosts, vector<int>& returnCosts) {
        int n = (int)departureCosts.size();
        if (n < 2) return -1;
        int best = INT_MAX;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int total = departureCosts[i] + returnCosts[j];
                if (total < best) best = total;
            }
        }
        return best;
    }
};
