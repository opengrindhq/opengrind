#include <vector>

using namespace std;

class Solution {
public:
    long long countPairs(int n, vector<vector<int>>& edges) {
        vector<vector<int>> adj(n);
        for (const auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }

        long long unreachable = 0;
        for (int start = 0; start < n; start++) {
            vector<bool> visited(n, false);
            visited[start] = true;
            vector<int> stack = {start};
            int reachable = 0;
            while (!stack.empty()) {
                int node = stack.back();
                stack.pop_back();
                reachable++;
                for (int neighbor : adj[node]) {
                    if (!visited[neighbor]) {
                        visited[neighbor] = true;
                        stack.push_back(neighbor);
                    }
                }
            }
            int missed = n - reachable;
            unreachable += missed;
        }

        // Each pair was missed twice, once from each of its nodes.
        return unreachable / 2;
    }
};
