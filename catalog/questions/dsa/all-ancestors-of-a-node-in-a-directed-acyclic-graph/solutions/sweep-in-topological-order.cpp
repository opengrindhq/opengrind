#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> getAncestors(int n, vector<vector<int>>& edges) {
        vector<vector<int>> children(n);
        vector<int> indegree(n, 0);
        for (auto& e : edges) {
            children[e[0]].push_back(e[1]);
            indegree[e[1]]++;
        }
        // Kahn's method: a node joins the order once all its parents are in it.
        vector<int> order;
        for (int v = 0; v < n; v++) if (indegree[v] == 0) order.push_back(v);
        for (size_t i = 0; i < order.size(); i++) {
            for (int c : children[order[i]]) {
                if (--indegree[c] == 0) order.push_back(c);
            }
        }
        vector<vector<bool>> has(n, vector<bool>(n, false));
        for (int v : order) {
            for (int c : children[v]) {
                has[c][v] = true;
                for (int u = 0; u < n; u++) if (has[v][u]) has[c][u] = true;
            }
        }
        vector<vector<int>> answer(n);
        for (int v = 0; v < n; v++) {
            for (int u = 0; u < n; u++) if (has[v][u]) answer[v].push_back(u);
        }
        return answer;
    }
};
