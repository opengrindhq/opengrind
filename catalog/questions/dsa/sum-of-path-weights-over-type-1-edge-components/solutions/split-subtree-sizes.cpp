#include <vector>
using namespace std;

class Solution {
public:
    int sumGoodPaths(int n, vector<vector<int>>& edges) {
        const long long MOD = 1000000007LL;
        vector<vector<pair<int, int>>> adj(n + 1);
        for (auto& e : edges) {
            if (e[2] == 1) {
                adj[e[0]].push_back({e[1], e[3]});
                adj[e[1]].push_back({e[0], e[3]});
            }
        }
        vector<bool> seen(n + 1, false);
        vector<int> parent(n + 1, 0), parentWeight(n + 1, 0);
        vector<long long> size(n + 1, 1);
        long long total = 0;
        for (int start = 1; start <= n; start++) {
            if (seen[start]) continue;
            seen[start] = true;
            vector<int> order;  // this group's vertices, each one after its parent
            vector<int> stack = {start};
            while (!stack.empty()) {
                int x = stack.back();
                stack.pop_back();
                order.push_back(x);
                for (auto& edge : adj[x]) {
                    int y = edge.first;
                    if (!seen[y]) {
                        seen[y] = true;
                        parent[y] = x;
                        parentWeight[y] = edge.second;
                        stack.push_back(y);
                    }
                }
            }
            long long comp = order.size();
            for (int i = (int)order.size() - 1; i >= 1; i--) {  // order[0] has no edge above it
                int child = order[i];
                long long below = size[child];
                long long above = comp - below;
                long long pairs = below * above;  // the good pairs whose path crosses the edge above child
                int weight = parentWeight[child];
                long long adds = weight * pairs % MOD;
                total = (total + adds) % MOD;
                int up = parent[child];
                size[up] += below;
            }
        }
        return (int)total;
    }
};
