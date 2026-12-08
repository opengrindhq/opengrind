#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countCompleteComponents(int n, vector<vector<int>>& edges) {
        vector<int> parent(n), compSize(n, 1), edgeTotal(n, 0);
        for (int v = 0; v < n; v++) parent[v] = v;
        auto find = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        for (const vector<int>& e : edges) {
            int ra = find(e[0]), rb = find(e[1]);
            if (ra != rb) {
                if (compSize[ra] < compSize[rb]) swap(ra, rb);
                parent[rb] = ra;
                compSize[ra] += compSize[rb];
            }
        }
        for (const vector<int>& e : edges) edgeTotal[find(e[0])]++;
        int complete = 0;
        for (int v = 0; v < n; v++) {
            if (find(v) == v) {
                long long k = compSize[v];
                if (edgeTotal[v] == k * (k - 1) / 2) complete++;
            }
        }
        return complete;
    }
};
