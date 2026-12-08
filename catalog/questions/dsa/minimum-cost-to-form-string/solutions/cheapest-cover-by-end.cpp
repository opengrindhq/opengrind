#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minCostToForm(vector<string>& parts, vector<int>& costs, string target) {
        int n = target.size();
        const int INF = 1000000000;
        vector<int> best(n + 1, INF);
        best[0] = 0;
        for (int end = 1; end <= n; end++) {
            for (size_t k = 0; k < parts.size(); k++) {
                int len = parts[k].size();
                int start = end - len;
                if (start < 0 || target.compare(start, len, parts[k]) != 0) continue;
                int cheapest = *min_element(best.begin() + start, best.begin() + end);
                if (cheapest < INF && cheapest + costs[k] < best[end]) best[end] = cheapest + costs[k];
            }
        }
        return best[n] == INF ? -1 : best[n];
    }
};
