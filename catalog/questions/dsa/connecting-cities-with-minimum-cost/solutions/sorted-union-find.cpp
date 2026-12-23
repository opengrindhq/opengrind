#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumCost(int n, vector<vector<int>>& edges) {
        vector<vector<int>> roads = edges;
        sort(roads.begin(), roads.end(), [](const vector<int>& a, const vector<int>& b) { return a[2] < b[2]; });
        vector<int> parent(n + 1);
        iota(parent.begin(), parent.end(), 0);
        int total = 0, joined = 0;
        for (const vector<int>& road : roads) {
            int u = road[0], v = road[1], cost = road[2];
            int rootU = find(parent, u), rootV = find(parent, v);
            if (rootU != rootV) {
                parent[rootU] = rootV;
                total += cost;
                joined++;
                if (joined == n - 1) break;
            }
        }
        return joined == n - 1 ? total : -1;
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
