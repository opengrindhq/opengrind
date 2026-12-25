#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findBridges(int n, vector<vector<int>>& edges) {
        adj.assign(n, {});
        for (int i = 0; i < (int)edges.size(); i++) {
            adj[edges[i][0]].push_back({edges[i][1], i});
            adj[edges[i][1]].push_back({edges[i][0], i});
        }
        tin.assign(n, -1);
        low.assign(n, -1);
        timer = 0;
        found.clear();
        visit(0, -1);
        sort(found.begin(), found.end());
        return found;
    }

private:
    vector<vector<pair<int, int>>> adj;
    vector<int> tin, low;
    int timer;
    vector<vector<int>> found;

    void visit(int v, int parentEdge) {
        int reach = timer++; // the smallest number this part can get back to
        tin[v] = low[v] = reach;
        for (auto step : adj[v]) {
            int to = step.first, idx = step.second;
            if (idx == parentEdge) continue;
            if (tin[to] != -1) {
                low[v] = reach = min(reach, tin[to]);
            } else {
                visit(to, idx);
                low[v] = reach = min(reach, low[to]);
                if (low[to] > tin[v]) {
                    found.push_back({min(v, to), max(v, to)});
                }
            }
        }
    }
};
