#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
    struct Step { int v, w, i; };
    vector<vector<Step>> adj;
    long long best = LLONG_MAX;
    vector<bool> answer;
    vector<int> route;
    vector<int> used;

    void finish(int depth, long long total) {
        if (total < best) {
            best = total;
            fill(answer.begin(), answer.end(), false);
        }
        if (total == best) {
            for (int k = 0; k < depth; k++) answer[used[k]] = true;
        }
    }

    void walk(int node, int depth, long long total) {
        if (node == (int)adj.size() - 1) {
            finish(depth, total);
            return;
        }
        for (const Step& edge : adj[node]) {
            int v = edge.v, w = edge.w, i = edge.i;
            auto stop = route.begin() + depth + 1;
            if (find(route.begin(), stop, v) != stop) continue;
            used[depth] = i;
            route[depth + 1] = v;
            walk(v, depth + 1, total + w);
        }
    }

public:
    vector<bool> markShortestEdges(int n, vector<vector<int>>& edges) {
        adj.assign(n, {});
        for (int i = 0; i < (int)edges.size(); i++) {
            int a = edges[i][0], b = edges[i][1], w = edges[i][2];
            adj[a].push_back({b, w, i});
            adj[b].push_back({a, w, i});
        }
        answer.assign(edges.size(), false);
        route.assign(n, 0);
        used.assign(n, 0);
        walk(0, 0, 0);
        return answer;
    }
};
