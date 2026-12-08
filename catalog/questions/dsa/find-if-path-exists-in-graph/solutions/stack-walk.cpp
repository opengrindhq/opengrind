#include <vector>
using namespace std;

class Solution {
public:
    bool validPath(int n, vector<vector<int>>& edges, int source, int destination) {
        vector<vector<int>> neighbours(n);
        for (const auto& edge : edges) {
            neighbours[edge[0]].push_back(edge[1]);
            neighbours[edge[1]].push_back(edge[0]);
        }
        vector<bool> seen(n, false);
        seen[source] = true;
        vector<int> pending = {source};
        while (!pending.empty()) {
            int vertex = pending.back();
            pending.pop_back();
            if (vertex == destination) {
                return true;
            }
            for (int nxt : neighbours[vertex]) {
                if (!seen[nxt]) {
                    seen[nxt] = true;
                    pending.push_back(nxt);
                }
            }
        }
        return false;
    }
};
