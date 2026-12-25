#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int minCostToSupplyWater(vector<int>& wells, vector<vector<int>>& pipes) {
        int n = wells.size();
        // Node 0 is an imaginary source. A well at a house is a line from the source to it.
        vector<vector<int>> options;
        for (int house = 1; house <= n; house++) options.push_back({0, house, wells[house - 1]});
        options.insert(options.end(), pipes.begin(), pipes.end());
        vector<int> group(n + 1);
        iota(group.begin(), group.end(), 0);
        int total = 0;
        for (int round = 0; round < n; round++) {
            const vector<int>* best = nullptr;
            for (const vector<int>& option : options) {
                int a = option[0], b = option[1], cost = option[2];
                if (group[a] != group[b] && (best == nullptr || cost < (*best)[2])) {
                    best = &option;
                }
            }
            int a = (*best)[0], b = (*best)[1], cost = (*best)[2];
            int oldLabel = group[b], newLabel = group[a];
            for (int node = 0; node <= n; node++) {
                if (group[node] == oldLabel) group[node] = newLabel;
            }
            total += cost;
        }
        return total;
    }
};
