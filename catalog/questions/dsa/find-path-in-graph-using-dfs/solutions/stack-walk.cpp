#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findPath(int n, vector<vector<int>>& edges, int start, int target) {
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        vector<bool> visited(n, false);
        visited[start] = true;
        // Each entry: a vertex on the route, and how many of its neighbours have been tried.
        vector<pair<int, int>> route;
        route.push_back({start, 0});
        while (!route.empty()) {
            int v = route.back().first;
            if (v == target) {
                vector<int> answer;
                for (int i = (int)route.size() - 1; i >= 0; i--) answer.push_back(route[i].first);
                return answer;
            }
            int tried = route.back().second;
            if (tried < (int)adj[v].size()) {
                route.back().second++;
                int w = adj[v][tried];
                if (!visited[w]) {
                    visited[w] = true;
                    route.push_back({w, 0});
                }
            } else {
                route.pop_back();
            }
        }
        return {};
    }
};
