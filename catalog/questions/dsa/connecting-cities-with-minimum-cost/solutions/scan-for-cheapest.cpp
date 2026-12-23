#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumCost(int n, vector<vector<int>>& edges) {
        vector<int> group(n + 1);
        iota(group.begin(), group.end(), 0);
        int total = 0, joined = 0;
        while (joined < n - 1) {
            const vector<int>* best = nullptr;
            for (const vector<int>& road : edges) {
                int u = road[0], v = road[1], cost = road[2];
                if (group[u] != group[v] && (best == nullptr || cost < (*best)[2])) {
                    best = &road;
                }
            }
            if (best == nullptr) return -1;
            int u = (*best)[0], v = (*best)[1], cost = (*best)[2];
            int oldLabel = group[v], newLabel = group[u];
            for (int city = 1; city <= n; city++) {
                if (group[city] == oldLabel) group[city] = newLabel;
            }
            total += cost;
            joined++;
        }
        return total;
    }
};
