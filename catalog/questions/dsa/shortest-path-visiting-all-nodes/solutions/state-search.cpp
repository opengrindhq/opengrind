#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestPathLength(vector<vector<int>>& graph) {
        int n = graph.size();
        int full = (1 << n) - 1;
        // A state is (node we stand on, set of nodes touched so far). Each edge costs one step.
        vector<vector<bool>> seen(n, vector<bool>(1 << n, false));
        queue<tuple<int, int, int>> q;
        for (int v = 0; v < n; v++) {
            seen[v][1 << v] = true;
            q.push(make_tuple(v, 1 << v, 0));
        }
        while (!q.empty()) {
            tuple<int, int, int> cur = q.front();
            q.pop();
            int node = get<0>(cur), visited = get<1>(cur), steps = get<2>(cur);
            if (visited == full) return steps;
            for (int nxt : graph[node]) {
                int nextVisited = visited | (1 << nxt);
                if (!seen[nxt][nextVisited]) {
                    seen[nxt][nextVisited] = true;
                    q.push(make_tuple(nxt, nextVisited, steps + 1));
                }
            }
        }
        return -1;
    }
};
