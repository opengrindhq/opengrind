#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minCostToForm(vector<string>& parts, vector<int>& costs, string target) {
        int n = target.size();
        const int INF = 1000000000;  // far above any real total, and safe to add a cost to
        vector<int> best(n + 1, INF);  // best[i]: the least cost to cover the first i letters
        best[0] = 0;
        for (int end = 1; end <= n; end++) {
            for (size_t k = 0; k < parts.size(); k++) {
                int len = parts[k].size();
                int start = end - len;
                if (start < 0 || target.compare(start, len, parts[k]) != 0) continue;
                // The cover before this part may stop anywhere from start to end - 1. Take the cheapest.
                int reach = start;
                for (int q = start + 1; q < end; q++) {
                    if (best[q] < best[reach]) reach = q;
                }
                int cheapest = best[reach];
                int total = cheapest + costs[k];
                best[end] = min(best[end], total);
            }
        }
        return best[n] == INF ? -1 : best[n];
    }
};
