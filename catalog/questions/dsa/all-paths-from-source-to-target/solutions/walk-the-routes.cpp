#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> allPathsSourceTarget(vector<vector<int>>& graph) {
        vector<vector<int>> routes;
        vector<int> route = {0};
        walk(graph, 0, route, routes);
        return routes;
    }

private:
    void walk(const vector<vector<int>>& graph, int node, vector<int>& route, vector<vector<int>>& routes) {
        int target = (int)graph.size() - 1;
        if (node == target) {
            routes.push_back(route);  // a copy: the route keeps changing
            return;
        }
        for (int nxt : graph[node]) {
            route.push_back(nxt);
            walk(graph, nxt, route, routes);
            route.pop_back();  // take it off again, so the next arrow starts from this node
        }
    }
};
