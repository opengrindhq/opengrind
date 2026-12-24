#include <vector>
using namespace std;

class Solution {
public:
    bool validPath(int n, vector<vector<int>>& edges, int source, int destination) {
        vector<bool> reached(n, false);
        reached[source] = true;
        bool changed = true;
        while (changed) {
            changed = false;
            for (const auto& edge : edges) {
                int u = edge[0];
                int v = edge[1];
                if (reached[u] != reached[v]) {
                    reached[u] = true;
                    reached[v] = true;
                    changed = true;
                }
            }
        }
        return reached[destination];
    }
};
