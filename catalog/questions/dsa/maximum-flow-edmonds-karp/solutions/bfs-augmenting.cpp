#include <algorithm>
#include <climits>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFlow(vector<vector<int>>& capacity, int source, int sink) {
        int n = capacity.size();
        vector<vector<int>> residual = capacity;
        int total = 0;
        while (true) {
            vector<int> parent(n, -1);
            parent[source] = source;
            queue<int> q;
            q.push(source);
            while (!q.empty() && parent[sink] == -1) {
                int u = q.front();
                q.pop();
                for (int v = 0; v < n; v++) {
                    if (parent[v] == -1 && residual[u][v] > 0) {
                        parent[v] = u;
                        q.push(v);
                    }
                }
            }
            if (parent[sink] == -1) return total;
            int push = INT_MAX;
            for (int v = sink; v != source; v = parent[v]) push = min(push, residual[parent[v]][v]);
            for (int v = sink; v != source; v = parent[v]) {
                residual[parent[v]][v] -= push;
                residual[v][parent[v]] += push;
            }
            total += push;
        }
    }
};
