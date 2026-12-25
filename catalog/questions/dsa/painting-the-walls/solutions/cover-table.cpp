#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int paintWalls(vector<int>& cost, vector<int>& time) {
        int n = cost.size();
        const long long INF = 1000000000000000000LL;

        // best[c]: the cheapest set of paid walls so far that covers c walls, capped at n
        vector<long long> best(n + 1, INF);
        best[0] = 0;
        for (int i = 0; i < n; i++) {
            int gain = time[i] + 1;
            // Going from high coverage to low means each wall is used at most once.
            for (int covered = n; covered >= 0; covered--) {
                if (best[covered] == INF) continue;
                int reach = min(n, covered + gain);
                long long total = best[covered] + cost[i];
                best[reach] = min(best[reach], total);
            }
        }
        return (int)best[n];
    }
};
