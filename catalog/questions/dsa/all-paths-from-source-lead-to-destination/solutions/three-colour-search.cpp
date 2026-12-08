#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool allPathsLeadToDestination(int n, vector<vector<int>>& edges, int source, int destination) {
        vector<vector<int>> graph(n);
        for (size_t k = 0; k < edges.size(); k++) {
            graph[edges[k][0]].push_back(edges[k][1]);
        }
        if (!graph[destination].empty()) return false;
        if (graph[source].empty()) return source == destination;
        // 0: not reached, 1: on the walk being explored, 2: every walk from here ends at the destination.
        vector<int> state(n, 0);
        state[source] = 1;
        vector<pair<int, int>> stack;
        stack.push_back(make_pair(source, 0));
        while (!stack.empty()) {
            int node = stack.back().first;
            int i = stack.back().second;
            stack.pop_back();
            if (i == (int)graph[node].size()) {
                state[node] = 2;
                continue;
            }
            stack.push_back(make_pair(node, i + 1));
            int nxt = graph[node][i];
            if (state[nxt] == 1) return false;
            if (state[nxt] == 2) continue;
            if (graph[nxt].empty() && nxt != destination) return false;
            state[nxt] = 1;
            stack.push_back(make_pair(nxt, 0));
        }
        return true;
    }
};
