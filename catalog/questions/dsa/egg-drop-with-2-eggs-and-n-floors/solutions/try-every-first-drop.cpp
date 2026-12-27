#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int twoEggDrop(int n) {
        // worst[k]: the fewest drops that always settle k floors with two eggs
        vector<int> worst(n + 1, 0);
        for (int k = 1; k <= n; k++) {
            int best = n;
            for (int x = 1; x <= k; x++) {
                // Drop first from floor x. A break leaves x - 1 floors, and the last egg climbs them one by one.
                // A survival leaves the k - x floors above, with both eggs.
                int ifBreaks = x - 1;
                int ifSurvives = worst[k - x];
                int worse = max(ifBreaks, ifSurvives);
                best = min(best, worse);
            }
            worst[k] = best + 1;
        }
        return worst[n];
    }
};
