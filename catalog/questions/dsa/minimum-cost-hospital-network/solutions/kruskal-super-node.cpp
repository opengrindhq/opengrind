#include <algorithm>
#include <array>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int minHospitalCost(int cities, vector<vector<int>>& roads, int hospitalCost) {
        int hub = cities;
        vector<int> parent(cities + 1);
        iota(parent.begin(), parent.end(), 0);
        auto find = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        vector<array<int, 3>> edges;
        for (auto& r : roads) edges.push_back({r[2], r[0], r[1]});
        for (int c = 0; c < cities; c++) edges.push_back({hospitalCost, c, hub});
        sort(edges.begin(), edges.end());
        int total = 0;
        for (auto& e : edges) {
            int ra = find(e[1]), rb = find(e[2]);
            if (ra != rb) {
                parent[ra] = rb;
                total += e[0];
            }
        }
        return total;
    }
};
