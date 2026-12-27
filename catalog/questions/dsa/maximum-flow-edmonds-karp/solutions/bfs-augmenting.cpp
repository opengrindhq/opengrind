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
            vector<int> route = {sink};
            while (route.back() != source) route.push_back(parent[route.back()]);
            reverse(route.begin(), route.end());
            int push = INT_MAX;
            for (size_t i = 1; i < route.size(); i++) push = min(push, residual[route[i - 1]][route[i]]);
            for (size_t i = 1; i < route.size(); i++) {
                int u = route[i - 1], v = route[i];
                residual[u][v] -= push;
                residual[v][u] += push;
            }
            total += push;
        }
    }
};
