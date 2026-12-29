#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<int> minCosts(vector<int>& cost, vector<int>& features) {
        int n = cost.size();
        const int INF = 1000000000;
        // best[k] is the cheapest total of k models that have both features between them.
        vector<int> best(n + 1, INF);
        // Each number pick is one group: its bit i says whether model i is in it.
        for (long long pick = 1; pick < (1LL << n); pick++) {
            vector<int> group;
            for (int i = 0; i < n; i++) {
                if (pick >> i & 1) group.push_back(i);
            }
            int count = group.size();
            int total = 0;
            int covers = 0;
            for (int i : group) {
                total += cost[i];
                covers |= features[i];
            }
            if (covers == 3 && total < best[count]) {
                best[count] = total;
            }
        }
        vector<int> result;
        for (int k = 1; k <= n; k++) {
            result.push_back(best[k] < INF ? best[k] : -1);
        }
        return result;
    }
};
