#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countCompleteComponents(int n, vector<vector<int>>& edges) {
        vector<int> parent(n), groupSize(n, 1), linkCount(n, 0);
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
                if (groupSize[ra] < groupSize[rb]) swap(ra, rb);
                parent[rb] = ra;
                groupSize[ra] += groupSize[rb];
            }
        }
        for (const vector<int>& e : edges) {
            int root = find(e[0]);
            linkCount[root]++;
        }
        int complete = 0;
        for (int v = 0; v < n; v++) {
            if (find(v) == v) {
                long long k = groupSize[v];
                long long pairs = k * (k - 1) / 2;
                if (linkCount[v] == pairs) complete++;
            }
        }
        return complete;
    }
};
