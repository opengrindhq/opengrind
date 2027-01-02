#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minEdgeReversals(int n, vector<vector<int>>& edges) {
        // Each road is stored at both ends: +1 when walking along it, -1 when walking against it.
        vector<vector<pair<int, int>>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back({e[1], 1});
            adj[e[1]].push_back({e[0], -1});
        }
        vector<int> answer(n, 0);
        for (int start = 0; start < n; start++) {
            // Walk out from this start, whatever the arrows say, and list the roads that point back at us.
            vector<pair<int, int>> toTurn;
            vector<bool> visited(n, false);
            visited[start] = true;
            vector<int> pending = {start};
            while (!pending.empty()) {
                int x = pending.back();
                pending.pop_back();
                for (auto& p : adj[x]) {
                    int y = p.first, d = p.second;
                    if (!visited[y]) {
                        visited[y] = true;
                        pending.push_back(y);
                        if (d == -1) toTurn.push_back({y, x});
                    }
                }
            }
            answer[start] = (int)toTurn.size();
        }
        return answer;
    }
};
