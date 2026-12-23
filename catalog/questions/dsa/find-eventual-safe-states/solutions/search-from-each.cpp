#include <vector>
using namespace std;

class Solution {
public:
    vector<int> eventualSafeNodes(vector<vector<int>>& graph) {
        int n = graph.size();
        vector<int> safe;
        for (int start = 0; start < n; start++) {
            vector<int> visited;
            vector<int> loop = findLoop(graph, start, visited);
            if (loop.empty()) safe.push_back(start);
        }
        return safe;
    }

private:
    // Depth-first search over the routes out of start. A route that returns to a node already on it
    // has gone round a loop: return that loop's nodes, or an empty list when every route ends.
    vector<int> findLoop(vector<vector<int>>& graph, int start, vector<int>& visited) {
        // 0 for a node not visited, 1 while it is on the current route, 2 once all its routes are explored
        vector<int> state(graph.size(), 0);
        state[start] = 1;
        visited.push_back(start);
        vector<int> route = {start};
        vector<int> next = {0};  // for each node on the route, which of its arrows to try next
        while (!route.empty()) {
            int node = route.back();
            int i = next.back();
            if (i < (int) graph[node].size()) {
                next.back()++;
                int target = graph[node][i];
                if (state[target] == 0) {
                    state[target] = 1;
                    visited.push_back(target);
                    route.push_back(target);
                    next.push_back(0);
                } else if (state[target] == 1) {
                    int first = 0;
                    while (route[first] != target) first++;
                    return vector<int>(route.begin() + first, route.end());
                }
            } else {
                state[node] = 2;
                route.pop_back();
                next.pop_back();
            }
        }
        return {};
    }
};
