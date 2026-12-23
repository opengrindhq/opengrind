#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findArticulationPoints(int n, vector<vector<int>>& edges) {
        adj.assign(n, {});
        for (int i = 0; i < (int)edges.size(); i++) {
            adj[edges[i][0]].push_back({edges[i][1], i});
            adj[edges[i][1]].push_back({edges[i][0], i});
        }
        tin.assign(n, -1);
        low.assign(n, -1);
        isCut.assign(n, false);
        timer = 0;
        for (int v = 0; v < n; v++) {
            if (tin[v] == -1) visit(v, -1, true);
        }
        vector<int> result;
        for (int v = 0; v < n; v++) {
            if (isCut[v]) result.push_back(v);
        }
        if (result.empty()) result.push_back(-1);
        return result;
    }

private:
    vector<vector<pair<int, int>>> adj;
    vector<int> tin, low;
    vector<bool> isCut;
    int timer;

    void visit(int v, int parentEdge, bool isRoot) {
        int reach = timer++;  // the smallest number this part can get back to
        tin[v] = low[v] = reach;
        int children = 0;
        for (auto step : adj[v]) {
            int to = step.first, idx = step.second;
            if (idx == parentEdge) continue;
            if (tin[to] != -1) {
                low[v] = reach = min(reach, tin[to]);
            } else {
                children++;
                visit(to, idx, false);
                if (!isRoot && low[to] >= tin[v]) isCut[v] = true;
                low[v] = reach = min(reach, low[to]);
            }
        }
        if (isRoot) isCut[v] = children >= 2;
    }
};
