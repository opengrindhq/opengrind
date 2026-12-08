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
        if (node == (int)graph.size() - 1) {
            routes.push_back(route);  // a copy: the route keeps changing
            return;
        }
        for (int next : graph[node]) {
            route.push_back(next);
            walk(graph, next, route, routes);
            route.pop_back();
        }
    }
};
