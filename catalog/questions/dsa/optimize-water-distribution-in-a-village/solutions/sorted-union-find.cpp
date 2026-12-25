#include <algorithm>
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
        sort(options.begin(), options.end(), [](const vector<int>& x, const vector<int>& y) { return x[2] < y[2]; });
        vector<int> parent(n + 1);
        iota(parent.begin(), parent.end(), 0);
        int total = 0;
        for (const vector<int>& option : options) {
            int a = option[0], b = option[1], cost = option[2];
            int rootA = find(parent, a), rootB = find(parent, b);
            if (rootA != rootB) {
                parent[rootA] = rootB;
                total += cost;
            }
        }
        return total;
    }

private:
    int find(vector<int>& parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
};
