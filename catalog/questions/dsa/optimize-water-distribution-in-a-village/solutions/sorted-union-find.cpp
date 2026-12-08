#include <algorithm>
#include <array>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int minCostToSupplyWater(vector<int>& wells, vector<vector<int>>& pipes) {
        int n = wells.size();
        // House 0 is the imaginary source: an option from it to a house is that house's well.
        vector<array<int, 3>> options;
        for (int i = 0; i < n; i++) options.push_back({wells[i], 0, i + 1});
        for (const vector<int>& p : pipes) options.push_back({p[2], p[0], p[1]});
        sort(options.begin(), options.end());
        vector<int> parent(n + 1);
        iota(parent.begin(), parent.end(), 0);
        int total = 0;
        for (const array<int, 3>& option : options) {
            int a = find(parent, option[1]), b = find(parent, option[2]);
            if (a != b) {
                parent[a] = b;
                total += option[0];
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
